// Сторінка екскурсії: опис, маршрут, вибір дати й часу
"use strict";

function initExcursion() {
  const excursion = getExcursion(new URLSearchParams(location.search).get("id"));
  if (!excursion) return;
  document.getElementById("not-found").hidden = true;
  document.getElementById("excursion").hidden = false;
  document.title = `${excursion.title} - Визначні місця м. Києва`;
  document.getElementById("crumb").textContent = excursion.title;
  document.getElementById("title").textContent = excursion.title;
  document.getElementById("description").textContent = excursion.description;

  const image = document.getElementById("image");
  image.src = `images/${excursion.cover}.svg`;
  image.alt = `Ілюстрація: ${DATA.landmarks.find((item) => item.slug === excursion.cover).name}`;

  fillFacts(document.getElementById("facts"), [
    ["Тривалість", plural(excursion.duration, "хвилина", "хвилини", "хвилин")],
    ["Ціна", `${excursion.price} грн з особи`],
    ["Група", `до ${excursion.groupSize} осіб`],
    ["Місце зустрічі", excursion.meeting],
    ["Найближче укриття", excursion.shelter],
  ]);

  document.getElementById("route").replaceChildren(...excursion.route.map((id) => {
    const landmark = DATA.landmarks.find((item) => item.id === id);
    const link = element("a", landmark.name);
    link.href = `landmarks/${landmark.slug}.html`;
    const item = element("li");
    item.append(link);
    return item;
  }));

  initSlots(excursion);
}

function choiceButton(title, note, onClick, disabled = false) {
  const button = element("button");
  button.type = "button";
  button.disabled = disabled;
  button.setAttribute("aria-pressed", "false");
  button.append(element("strong", title), note);
  button.addEventListener("click", () => {
    button.parentElement.querySelectorAll("button").forEach((item) => {
      item.setAttribute("aria-pressed", String(item === button));
    });
    onClick();
  });
  return button;
}

function initSlots(excursion) {
  const slots = openSlots(excursion.id);
  const days = document.getElementById("days");
  const times = document.getElementById("times");
  const next = document.getElementById("book");
  document.getElementById("no-slots").hidden = slots.length > 0;
  document.getElementById("slots").hidden = slots.length === 0;

  const showTimes = (date) => {
    next.hidden = true;
    times.replaceChildren(...slots.filter((slot) => slot.startsAt.startsWith(date)).map((slot) => {
      const free = freeSeats(slot);
      const note = free > 0 ? plural(free, "місце", "місця", "місць") : "місць немає";
      return choiceButton(formatTime(slot.startsAt), note, () => {
        next.href = `booking.html?slot=${slot.id}`;
        next.hidden = false;
      }, free <= 0);
    }));
  };

  const dates = [...new Set(slots.map((slot) => slot.startsAt.slice(0, 10)))];
  days.replaceChildren(...dates.map((date) => {
    return choiceButton(formatDate(`${date}T12:00`), formatWeekday(`${date}T12:00`), () => showTimes(date));
  }));
  if (dates.length) days.firstElementChild.click();
}

initExcursion();
