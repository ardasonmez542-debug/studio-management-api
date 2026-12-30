// Tarih, saat, para ve arama yardımcıları. Tarihler API'deki gibi "2026-12-31" biçimindedir.
const ISTANBUL = 'Europe/Istanbul';

// Gün ortasını kullanmak, saat dilimi yüzünden bir gün kaymayı önler.
const toDate = (date) => new Date(`${date}T12:00:00Z`);

// Verilen anın İstanbul'daki tarihi. en-CA biçimi yıl-ay-gün yazar.
export const localDate = (instant) => new Intl.DateTimeFormat('en-CA', { timeZone: ISTANBUL }).format(new Date(instant));
export const gymDate = () => localDate(Date.now());

export function addDays(date, days) {
  const result = toDate(date);
  result.setUTCDate(result.getUTCDate() + days);
  return result.toISOString().slice(0, 10);
}

// Haftanın pazartesi günü. getUTCDay pazarı 0, pazartesiyi 1 sayar.
export function weekStart(date) {
  const daysSinceMonday = (toDate(date).getUTCDay() + 6) % 7;
  return addDays(date, -daysSinceMonday);
}

// Bu ay dahil son aylar: ["2026-12", "2026-11", ...]
export function lastMonths(count) {
  const months = [];
  const date = toDate(`${gymDate().slice(0, 7)}-01`);
  for (let i = 0; i < count; i++) {
    months.push(date.toISOString().slice(0, 7));
    date.setUTCMonth(date.getUTCMonth() - 1);
  }
  return months;
}

const formatDate = (date, options) => new Intl.DateTimeFormat('tr-TR', { timeZone: 'UTC', ...options }).format(toDate(date));
export const longDate = (date) => formatDate(date, { day: 'numeric', month: 'long', year: 'numeric' }); // 31 Aralık 2026
export const shortDate = (date) => formatDate(date, { day: 'numeric', month: 'short', year: 'numeric' }); // 31 Ara 2026
export const dayMonth = (date) => formatDate(date, { day: 'numeric', month: 'short' }); // 31 Ara
export const weekday = (date) => formatDate(date, { weekday: 'long' }); // Perşembe
export const shortWeekday = (date) => formatDate(date, { weekday: 'short' }); // Per
export const monthLabel = (month) => formatDate(`${month}-01`, { month: 'long', year: 'numeric' }); // Aralık 2026
export const shortMonth = (month) => formatDate(`${month}-01`, { month: 'short' }); // Ara

// Kaydın saati: 18:30
export function clock(instant) {
  return new Intl.DateTimeFormat('tr-TR', { timeZone: ISTANBUL, hour: '2-digit', minute: '2-digit' }).format(new Date(instant));
}

// ₺1.500 veya ₺1.500,50
export function money(value) {
  const decimals = Number.isInteger(value) ? 0 : 2;
  return new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY', minimumFractionDigits: decimals }).format(value);
}

// "ayşe", "AYSE" ve "Ayşe" aynı aramada bulunur: küçük harfe çevirir, harflerin işaretlerini siler.
export function searchKey(text) {
  return text
    .toLocaleLowerCase('tr-TR')
    .replaceAll('ı', 'i')
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '');
}
