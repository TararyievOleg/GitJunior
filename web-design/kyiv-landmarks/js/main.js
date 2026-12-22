// Спільні функції: меню, панорама, форматування дат, діалог згоди
"use strict";

document.documentElement.classList.add("js");

const MONTHS = ["січня", "лютого", "березня", "квітня", "травня", "червня",
  "липня", "серпня", "вересня", "жовтня", "листопада", "грудня"];
const WEEKDAYS = ["Неділя", "Понеділок", "Вівторок", "Середа", "Четвер", "П’ятниця", "Субота"];

function formatDate(iso) {
  const date = new Date(iso);
  return `${date.getDate()} ${MONTHS[date.getMonth()]}`;
}

function formatWeekday(iso) {
  return WEEKDAYS[new Date(iso).getDay()];
}

function formatTime(iso) {
  return iso.slice(11, 16);
}

// Правильна форма слова після числа: 1 місце, 2 місця, 5 місць
function plural(number, one, few, many) {
  const tens = number % 100;
  const units = number % 10;
  if (units === 1 && tens !== 11) return `${number} ${one}`;
  if (units >= 2 && units <= 4 && (tens < 12 || tens > 14)) return `${number} ${few}`;
  return `${number} ${many}`;
}

// Створює елемент з текстом. Текст додається безпечно, без innerHTML
function element(tag, text = "", className = "") {
  const node = document.createElement(tag);
  if (text) node.textContent = text;
  if (className) node.className = className;
  return node;
}

function fillFacts(list, facts) {
  list.replaceChildren(...facts.map(([name, value]) => {
    const row = element("div");
    row.append(element("dt", name), element("dd", value));
    return row;
  }));
}

function initMenu() {
  const button = document.querySelector(".menu-button");
  const nav = document.querySelector(".site-nav");
  const setOpen = (open) => {
    nav.classList.toggle("is-open", open);
    button.setAttribute("aria-expanded", String(open));
    button.textContent = open ? "Закрити" : "Меню";
  };
  button.addEventListener("click", () => setOpen(!nav.classList.contains("is-open")));
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && nav.classList.contains("is-open")) {
      setOpen(false);
      button.focus();
    }
  });
}

function initPanorama() {
  const list = document.querySelector(".skyline");
  if (!list) return;
  document.querySelectorAll("[data-scroll]").forEach((button) => {
    button.addEventListener("click", () => {
      const step = list.firstElementChild.offsetWidth * 2;
      const smooth = !window.matchMedia("(prefers-reduced-motion: reduce)").matches;
      list.scrollBy({ left: step * Number(button.dataset.scroll), behavior: smooth ? "smooth" : "auto" });
    });
  });
}

function initDialogs() {
  document.querySelectorAll("[data-dialog]").forEach((button) => {
    button.addEventListener("click", () => document.getElementById(button.dataset.dialog).showModal());
  });
}

initMenu();
initPanorama();
initDialogs();
