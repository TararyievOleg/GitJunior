// Сховище бронювань. У навчальній версії замість сервера працює localStorage
"use strict";

const STORE_KEY = "kyiv-excursions";
const HOLD_MINUTES = 15;
const REFUND_HOURS = 24;
let memoryStore = [];

function loadBookings() {
  try {
    return JSON.parse(localStorage.getItem(STORE_KEY)) || [];
  } catch {
    return memoryStore;
  }
}

function saveBookings(bookings) {
  memoryStore = bookings;
  try {
    localStorage.setItem(STORE_KEY, JSON.stringify(bookings));
  } catch {
    // Сховище недоступне: дані лишаються в пам'яті до закриття сторінки
  }
}

// Неоплачене бронювання діє 15 хвилин, потім місця звільняються
function currentBookings() {
  const bookings = loadBookings();
  let changed = false;
  bookings.forEach((booking) => {
    if (booking.status === "очікує оплати" && Date.now() > booking.holdUntil) {
      booking.status = "скасовано";
      changed = true;
    }
  });
  if (changed) saveBookings(bookings);
  return bookings;
}

function getSlot(id) {
  return DATA.slots.find((slot) => slot.id === Number(id));
}

function getExcursion(id) {
  return DATA.excursions.find((excursion) => excursion.id === Number(id));
}

function openSlots(excursionId) {
  return DATA.slots.filter((slot) => slot.excursionId === excursionId && new Date(slot.startsAt) > new Date());
}

// Вільні місця = розмір групи - місця з бази - місця з цього браузера
function freeSeats(slot) {
  const group = getExcursion(slot.excursionId).groupSize;
  return currentBookings()
    .filter((booking) => booking.slotId === slot.id)
    .reduce((free, booking) => {
      if (booking.fromDatabase) return booking.status === "скасовано" ? free + booking.seats : free;
      return booking.status === "скасовано" ? free : free - booking.seats;
    }, group - slot.booked);
}

function createBooking({ slotId, name, email, phone, seats }) {
  const bookings = currentBookings();
  const last = Math.max(DATA.lastNumber, ...bookings.map((item) => Number(item.number.slice(3))));
  const booking = {
    number: `KE-${String(last + 1).padStart(6, "0")}`,
    slotId, name, email, phone, seats,
    status: "очікує оплати",
    holdUntil: Date.now() + HOLD_MINUTES * 60 * 1000,
  };
  saveBookings([...bookings, booking]);
  return booking;
}

function findBooking(number, email) {
  const same = (item) => item.number === number.trim().toUpperCase()
    && (email === undefined || item.email.toLowerCase() === email.trim().toLowerCase());
  return currentBookings().find(same) || DATA.demoBookings.find(same);
}

function setStatus(number, status) {
  const bookings = currentBookings();
  let booking = bookings.find((item) => item.number === number);
  if (!booking) {
    booking = { ...DATA.demoBookings.find((item) => item.number === number) };
    bookings.push(booking);
  }
  booking.status = status;
  saveBookings(bookings);
  return booking;
}

function bookingTotal(booking) {
  return getExcursion(getSlot(booking.slotId).excursionId).price * booking.seats;
}

function canRefund(booking) {
  const hours = (new Date(getSlot(booking.slotId).startsAt) - Date.now()) / 3600000;
  return hours >= REFUND_HOURS;
}

function bookingFacts(booking) {
  const slot = getSlot(booking.slotId);
  const excursion = getExcursion(slot.excursionId);
  return [
    ["Екскурсія", excursion.title],
    ["Дата й час", `${formatDate(slot.startsAt)}, ${formatTime(slot.startsAt)}`],
    ["Кількість осіб", String(booking.seats)],
    ["Сума", `${bookingTotal(booking)} грн`],
    ["Місце зустрічі", excursion.meeting],
    ["Найближче укриття", excursion.shelter],
  ];
}
