// Бронювання: форма з перевіркою, оплата, квиток, пошук і скасування
"use strict";

const params = new URLSearchParams(location.search);

const RULES = {
  name: (value) => (/^[\p{L}’'ʼ-]{2,}(\s+[\p{L}’'ʼ-]{2,})+$/u.test(value) ? "" : "Вкажіть ім’я та прізвище, наприклад: Олена Коваль"),
  email: (value) => (/^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/.test(value) ? "" : "Перевірте адресу, наприклад: name@example.com"),
  phone: (value) => (/^\+380\d{9}$/.test(value.replace(/[\s()-]/g, "")) ? "" : "Вкажіть номер у форматі +380XXXXXXXXX"),
};

function showError(input, message) {
  document.getElementById(`${input.id}-error`).textContent = message;
  input.setAttribute("aria-invalid", String(Boolean(message)));
  return !message;
}

function initBookingForm() {
  const form = document.getElementById("booking-form");
  if (!form) return;
  const slot = getSlot(params.get("slot"));
  const free = slot && new Date(slot.startsAt) > new Date() ? freeSeats(slot) : 0;
  document.getElementById("no-slot").hidden = free > 0;
  document.getElementById("booking").hidden = free <= 0;
  if (free <= 0) return;

  const excursion = getExcursion(slot.excursionId);
  const { name, email, phone, seats, consent } = form.elements;
  seats.max = free;
  document.getElementById("seats-hint").textContent = `Вільно ${plural(free, "місце", "місця", "місць")}`;
  fillFacts(document.getElementById("summary"), [
    ["Екскурсія", excursion.title],
    ["Дата й час", `${formatDate(slot.startsAt)}, ${formatTime(slot.startsAt)}`],
    ["Ціна", `${excursion.price} грн з особи`],
  ]);

  const checkSeats = () => {
    const value = Number(seats.value);
    if (!Number.isInteger(value) || value < 1) return showError(seats, "Вкажіть кількість осіб: 1 або більше");
    if (value > free) return showError(seats, `Вільно лише ${plural(free, "місце", "місця", "місць")}`);
    return showError(seats, "");
  };
  const checkText = (input) => showError(input, RULES[input.name](input.value.trim()));
  const checkConsent = () => showError(consent, consent.checked ? "" : "Без згоди ми не можемо зберегти бронювання");
  const updateTotal = () => {
    const value = Number(seats.value);
    const valid = Number.isInteger(value) && value > 0 && value <= free;
    document.getElementById("total").textContent = valid ? `Разом: ${value * excursion.price} грн` : "";
  };

  // Поле перевіряється, коли користувач його залишає
  [name, email, phone].forEach((input) => input.addEventListener("blur", () => checkText(input)));
  seats.addEventListener("input", () => { checkSeats(); updateTotal(); });
  consent.addEventListener("change", checkConsent);
  updateTotal();

  form.addEventListener("submit", (event) => {
    event.preventDefault();
    const results = [checkText(name), checkText(email), checkText(phone), checkSeats(), checkConsent()];
    if (results.includes(false)) {
      form.querySelector('[aria-invalid="true"]').focus();
      return;
    }
    const booking = createBooking({
      slotId: slot.id,
      name: name.value.trim(),
      email: email.value.trim(),
      phone: phone.value.replace(/[\s()-]/g, ""),
      seats: Number(seats.value),
    });
    location.href = `payment.html?number=${booking.number}`;
  });
}

function initPayment() {
  const page = document.getElementById("payment");
  if (!page) return;
  const booking = findBooking(params.get("number") || "");
  const active = booking && booking.status === "очікує оплати";
  page.hidden = !active;
  document.getElementById("no-payment").hidden = Boolean(active);
  if (!active) return;

  fillFacts(document.getElementById("summary"), [["Номер бронювання", booking.number], ...bookingFacts(booking).slice(0, 4)]);
  document.getElementById("pay").textContent = `Оплатити ${bookingTotal(booking)} грн`;

  // Зворотний відлік утримання місць
  const timer = document.getElementById("timer");
  const tick = () => {
    const left = Math.max(0, Math.round((booking.holdUntil - Date.now()) / 1000));
    timer.textContent = `${Math.floor(left / 60)}:${String(left % 60).padStart(2, "0")}`;
    if (left === 0) location.reload();
  };
  tick();
  setInterval(tick, 1000);

  document.getElementById("pay").addEventListener("click", () => {
    if (findBooking(booking.number).status !== "очікує оплати") {
      location.reload();
      return;
    }
    setStatus(booking.number, "підтверджено");
    location.replace(`confirmation.html?number=${booking.number}`);
  });
  document.getElementById("refuse").addEventListener("click", () => {
    setStatus(booking.number, "скасовано");
    location.replace(`excursion.html?id=${getSlot(booking.slotId).excursionId}`);
  });
}

function initConfirmation() {
  const ticket = document.getElementById("ticket");
  if (!ticket) return;
  const booking = findBooking(params.get("number") || "");
  const confirmed = booking && booking.status === "підтверджено";
  ticket.hidden = !confirmed;
  document.getElementById("no-ticket").hidden = Boolean(confirmed);
  if (!confirmed) return;
  document.getElementById("number").textContent = booking.number;
  fillFacts(document.getElementById("facts"), [["Відвідувач", booking.name], ...bookingFacts(booking)]);
  document.getElementById("print").addEventListener("click", () => window.print());
}

function initMyBooking() {
  const form = document.getElementById("find-form");
  if (!form) return;
  const result = document.getElementById("result");
  const message = document.getElementById("message");
  const cancel = document.getElementById("cancel");
  const dialog = document.getElementById("cancel-dialog");
  let current = null;

  const show = (booking) => {
    current = booking;
    result.hidden = false;
    document.getElementById("number").textContent = booking.number;
    fillFacts(document.getElementById("facts"), [["Статус", booking.status], ...bookingFacts(booking)]);
    const future = new Date(getSlot(booking.slotId).startsAt) > new Date();
    cancel.hidden = booking.status !== "підтверджено" || !future;
  };

  form.addEventListener("submit", (event) => {
    event.preventDefault();
    const booking = findBooking(form.elements.number.value, form.elements.email.value);
    result.hidden = true;
    message.hidden = Boolean(booking);
    message.className = "notice bad";
    message.textContent = "Бронювання не знайдено. Перевірте номер і e-mail, указаний під час бронювання.";
    if (booking) show(booking);
  });

  cancel.addEventListener("click", () => {
    document.getElementById("refund").textContent = canRefund(current)
      ? `До початку не менше ${REFUND_HOURS} годин, тому повернемо всю суму: ${bookingTotal(current)} грн.`
      : `До початку менше ${REFUND_HOURS} годин, тому кошти не повертаються.`;
    dialog.showModal();
  });

  dialog.querySelector("form").addEventListener("submit", (event) => {
    if (event.submitter.value !== "cancel-booking") return;
    show(setStatus(current.number, "скасовано"));
    message.hidden = false;
    message.className = "notice";
    message.textContent = "Бронювання скасовано, місця знову доступні іншим відвідувачам.";
  });
}

initBookingForm();
initPayment();
initConfirmation();
initMyBooking();
