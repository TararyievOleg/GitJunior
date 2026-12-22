// Дані, експортовані з бази kyiv_excursions (модуль 2)
"use strict";

const DATA = {
  landmarks: [
    { id: 1, slug: "sofia", name: "Софійський собор", district: "Шевченківський" },
    { id: 2, slug: "golden-gate", name: "Золоті ворота", district: "Шевченківський" },
    { id: 3, slug: "lavra", name: "Києво-Печерська лавра", district: "Печерський" },
    { id: 4, slug: "andriivska", name: "Андріївська церква", district: "Шевченківський" },
    { id: 5, slug: "mykhailivskyi", name: "Михайлівський Золотоверхий монастир", district: "Шевченківський" },
    { id: 6, slug: "mariinskyi", name: "Маріїнський палац", district: "Печерський" },
    { id: 7, slug: "opera", name: "Національна опера України", district: "Шевченківський" },
    { id: 8, slug: "chimeras", name: "Будинок з химерами", district: "Печерський" },
    { id: 9, slug: "war-museum", name: "Національний музей історії України у Другій світовій війні", district: "Печерський" },
    { id: 10, slug: "kontraktova", name: "Контрактова площа", district: "Подільський" },
    { id: 11, slug: "pyrohiv", name: "Музей народної архітектури та побуту (Пирогів)", district: "Голосіївський" },
    { id: 12, slug: "vdng", name: "ВДНГ", district: "Голосіївський" },
  ],
  excursions: [
    { id: 1, title: "Софія Київська та Золоті ворота", description: "Головні пам’ятки княжого Києва за одну прогулянку.", duration: 120, price: 350, groupSize: 15, meeting: "вул. Володимирська, 24, біля входу", shelter: "станція метро «Золоті ворота»", route: [1, 2], cover: "sofia", districts: ["Шевченківський"] },
    { id: 2, title: "Печерські пагорби", description: "Маріїнський палац, лавра та музейний комплекс над Дніпром.", duration: 180, price: 400, groupSize: 12, meeting: "станція метро «Арсенальна», вихід", shelter: "станція метро «Арсенальна»", route: [6, 3, 9], cover: "mariinskyi", districts: ["Печерський"] },
    { id: 3, title: "Поділ та Андріївський узвіз", description: "Від торгового Подолу вгору до Андріївської церкви.", duration: 120, price: 300, groupSize: 15, meeting: "Контрактова площа, біля фонтана «Самсон»", shelter: "станція метро «Контрактова площа»", route: [10, 4], cover: "kontraktova", districts: ["Подільський", "Шевченківський"] },
    { id: 4, title: "Вечірнє Верхнє місто", description: "Вечірній маршрут між соборами Верхнього міста.", duration: 90, price: 250, groupSize: 15, meeting: "вул. Володимирська, 24, біля входу", shelter: "станція метро «Золоті ворота»", route: [1, 5, 4], cover: "mykhailivskyi", districts: ["Шевченківський"] },
    { id: 5, title: "Пирогів: українське село", description: "Традиційна архітектура різних регіонів України.", duration: 240, price: 450, groupSize: 20, meeting: "станція метро «ВДНГ», вихід до павільйонів", shelter: "станція метро «ВДНГ»", route: [11], cover: "pyrohiv", districts: ["Голосіївський"] },
    { id: 6, title: "Театральний Київ", description: "Історія опери та театральних кварталів міста.", duration: 90, price: 320, groupSize: 12, meeting: "вул. Володимирська, 24, біля входу", shelter: "станція метро «Золоті ворота»", route: [2, 7], cover: "opera", districts: ["Шевченківський"] },
    { id: 7, title: "ВДНГ: архітектура павільйонів", description: "Павільйони та парк виставкового комплексу.", duration: 90, price: 200, groupSize: 20, meeting: "станція метро «ВДНГ», вихід до павільйонів", shelter: "станція метро «ВДНГ»", route: [12], cover: "vdng", districts: ["Голосіївський"] },
  ],
  slots: [
    { id: 14, excursionId: 2, startsAt: "2027-01-09T11:00", booked: 6 },
    { id: 13, excursionId: 1, startsAt: "2027-01-09T13:00", booked: 7 },
    { id: 15, excursionId: 3, startsAt: "2027-01-10T12:00", booked: 7 },
    { id: 16, excursionId: 1, startsAt: "2027-01-16T10:00", booked: 15 },
    { id: 19, excursionId: 2, startsAt: "2027-01-16T11:00", booked: 5 },
    { id: 17, excursionId: 1, startsAt: "2027-01-16T13:00", booked: 8 },
    { id: 18, excursionId: 1, startsAt: "2027-01-16T16:00", booked: 3 },
    { id: 22, excursionId: 5, startsAt: "2027-01-17T10:00", booked: 13 },
    { id: 20, excursionId: 3, startsAt: "2027-01-17T12:00", booked: 0 },
    { id: 21, excursionId: 4, startsAt: "2027-01-17T17:00", booked: 4 },
  ],
  demoBookings: [
    { number: "KE-000127", slotId: 17, name: "Олена Коваль", email: "visitor01@example.com", phone: "+380000000101", seats: 2, status: "підтверджено", fromDatabase: true },
  ],
  lastNumber: 145,
};
