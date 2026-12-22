// Каталог місць та екскурсій: фільтри й перемикач «Список / Карта»
"use strict";

function initLandmarkFilters() {
  const form = document.getElementById("landmark-filters");
  if (!form) return;
  const cards = [...document.querySelectorAll("#landmark-list > li")];
  const pins = [...document.querySelectorAll("#landmark-map [data-id]")];
  const count = document.getElementById("count");

  const apply = () => {
    const query = form.elements.query.value.trim().toLowerCase();
    const district = form.elements.district.value;
    const category = form.elements.category.value;
    const visible = new Set();
    cards.forEach((card) => {
      const match = card.dataset.name.toLowerCase().includes(query)
        && (!district || card.dataset.district === district)
        && (!category || card.dataset.category === category);
      card.hidden = !match;
      if (match) visible.add(card.dataset.id);
    });
    pins.forEach((pin) => { pin.style.display = visible.has(pin.dataset.id) ? "" : "none"; });
    count.textContent = visible.size
      ? `Знайдено ${plural(visible.size, "місце", "місця", "місць")}`
      : "Нічого не знайдено. Змініть район, категорію або текст пошуку.";
  };

  form.addEventListener("input", apply);
  form.addEventListener("submit", (event) => event.preventDefault());
  apply();
}

function initViewSwitch() {
  const buttons = document.querySelectorAll("[data-view]");
  buttons.forEach((button) => {
    button.addEventListener("click", () => {
      buttons.forEach((item) => item.setAttribute("aria-pressed", String(item === button)));
      document.getElementById("landmark-list").hidden = button.dataset.view !== "list";
      document.getElementById("landmark-map").hidden = button.dataset.view !== "map";
    });
  });
}

function initExcursionFilters() {
  const form = document.getElementById("excursion-filters");
  if (!form) return;
  const cards = [...document.querySelectorAll("#excursion-list > li")];
  const count = document.getElementById("count");

  // Значення з адреси: пошук на головній сторінці передає дату й район
  const params = new URLSearchParams(location.search);
  form.elements.date.value = params.get("date") || "";
  form.elements.district.value = params.get("district") || "";

  const apply = () => {
    const date = form.elements.date.value;
    const district = form.elements.district.value;
    const price = Number(form.elements.price.value) || Infinity;
    let found = 0;
    cards.forEach((card) => {
      const excursion = DATA.excursions.find((item) => item.id === Number(card.dataset.id));
      const slots = openSlots(excursion.id);
      const match = excursion.price <= price
        && (!district || excursion.districts.includes(district))
        && (!date || slots.some((slot) => slot.startsAt.startsWith(date)));
      card.hidden = !match;
      if (match) found += 1;
      card.querySelector("[data-next]").textContent = slots.length
        ? `Найближча: ${formatDate(slots[0].startsAt)}, ${formatTime(slots[0].startsAt)}`
        : "Розклад уточнюється";
      if (!slots.length) card.querySelector(".button").textContent = "Докладніше";
    });
    count.textContent = found
      ? `Знайдено ${plural(found, "екскурсію", "екскурсії", "екскурсій")}`
      : "На ці умови екскурсій немає. Оберіть іншу дату або район.";
  };

  form.addEventListener("input", apply);
  form.addEventListener("reset", () => setTimeout(apply));
  form.addEventListener("submit", (event) => event.preventDefault());
  apply();
}

initLandmarkFilters();
initViewSwitch();
initExcursionFilters();
