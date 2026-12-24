// Servislerin ortak istek adresini, JSON yanıtını ve hata mesajlarını yönetir.
export const API_URL = (import.meta.env?.VITE_API_URL || 'http://localhost:5050').replace(/\/+$/, '');

export class ApiError extends Error {
  constructor(message, status = 0, details = []) {
    super(message);
    this.status = status;
    this.details = details;
  }
}

export async function request(path, { method = 'GET', body, signal } = {}) {
  let response;
  try {
    // API'nin ana adresini servisten gelen yolla birleştirip isteği göndeririz.
    response = await fetch(`${API_URL}${path}`, {
      method,
      // Yönetici oturum çerezi API'ye gönderilir.
      credentials: 'include',
      signal: signal ? AbortSignal.any([signal, AbortSignal.timeout(15000)]) : AbortSignal.timeout(15000),
      headers: body === undefined ? { Accept: 'application/json' } : { Accept: 'application/json', 'Content-Type': 'application/json' },
      ...(body === undefined ? {} : { body: JSON.stringify(body) }),
    });
  } catch (error) {
    if (signal?.aborted) throw error;
    throw new ApiError(method === 'GET'
      ? 'API’ye ulaşılamadı. API kapalı olabilir; bağlantıyı ve CORS ayarını kontrol edin.'
      : 'API yanıtı alınamadı. İşlem kaydedilmiş olabilir; yeniden göndermeden önce listeyi yenileyerek kontrol edin.');
  }
  if (response.status === 204) return null;
  // API'nin JSON yanıtını JavaScript'te kullanabileceğimiz veriye dönüştürürüz.
  const data = await response.json().catch(() => null);
  if (!response.ok) {
    // Oturum bittiyse uygulama giriş ekranına döner.
    if (response.status === 401 && !path.startsWith('/api/auth/')) window.dispatchEvent(new Event('gym:signed-out'));
    const details = data?.errors ? Object.values(data.errors).flat() : [];
    throw new ApiError(data?.detail || data?.title || ({ 401: 'Oturum kapalı. Yeniden giriş yapın.', 404: 'Kayıt bulunamadı.', 429: 'Çok fazla deneme yapıldı. Bir dakika bekleyip yeniden deneyin.', 503: 'Veritabanına şu anda erişilemiyor.' }[response.status]) || 'API isteği tamamlanamadı.', response.status, details);
  }
  if (data === null) throw new ApiError('API beklenen JSON yanıtını döndürmedi.', response.status);
  return data;
}

// Bugünün tarihi, tarayıcının konumundan bağımsız olarak İstanbul saatine göre hesaplanır.
export const gymDate = () => new Intl.DateTimeFormat('en-CA', { timeZone: 'Europe/Istanbul' }).format(new Date());
export const addDays = (date, days) => {
  const next = new Date(`${date}T12:00:00Z`);
  next.setUTCDate(next.getUTCDate() + days);
  return next.toISOString().slice(0, 10);
};
// Haftanın pazartesi günü.
export const weekStart = (date) => addDays(date, -((new Date(`${date}T12:00:00Z`).getUTCDay() + 6) % 7));

const format = (options) => {
  const formatter = new Intl.DateTimeFormat('tr-TR', { timeZone: 'UTC', ...options });
  return (date) => formatter.format(new Date(`${date}T12:00:00Z`));
};
export const longDate = format({ day: 'numeric', month: 'long', year: 'numeric' });
export const shortDate = format({ day: 'numeric', month: 'short', year: 'numeric' });
export const dayMonth = format({ day: 'numeric', month: 'short' });
export const weekday = format({ weekday: 'long' });
export const shortWeekday = format({ weekday: 'short' });
const month = format({ month: 'long', year: 'numeric' });
const shortMonthName = format({ month: 'short' });
export const monthLabel = (value) => month(`${value}-01`);
export const shortMonth = (value) => shortMonthName(`${value}-01`);
export const clock = (instant) => new Intl.DateTimeFormat('tr-TR', { timeZone: 'Europe/Istanbul', hour: '2-digit', minute: '2-digit' }).format(new Date(instant));
export const money = (value) => new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY', minimumFractionDigits: Number.isInteger(value) ? 0 : 2 }).format(value);
// "ayşe", "AYSE" ve "Ayşe" aynı aramada bulunur.
export const searchKey = (text) => text.toLocaleLowerCase('tr-TR').replaceAll('ı', 'i').normalize('NFD').replace(/[\u0300-\u036f]/g, '');
