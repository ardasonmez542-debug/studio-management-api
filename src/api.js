// API ile konuşan tek yer: adresi ekler, isteği gönderir, yanıtı veya hatayı döndürür.
export const API_URL = import.meta.env?.VITE_API_URL || 'http://localhost:5050';
const TIMEOUT = 15000;

// API yanıtta açıklama göndermezse gösterilecek mesajlar.
const DEFAULT_MESSAGES = {
  401: 'Oturum kapalı. Yeniden giriş yapın.',
  404: 'Kayıt bulunamadı.',
  429: 'Çok fazla deneme yapıldı. Bir dakika bekleyip yeniden deneyin.',
  503: 'Veritabanına şu anda erişilemiyor.',
};

export class ApiError extends Error {
  constructor(message, status = 0, details = []) {
    super(message);
    this.status = status;
    this.details = details;
  }
}

export const get = (path, options) => request('GET', path, undefined, options);
export const post = (path, body) => request('POST', path, body);
export const put = (path, body) => request('PUT', path, body);
export const remove = (path) => request('DELETE', path);

async function request(method, path, body, { signal } = {}) {
  const response = await send(method, path, body, signal);
  if (response.status === 204) return null; // 204: işlem tamam, yanıtta veri yok

  const data = await response.json().catch(() => null);
  if (!response.ok) {
    // Oturum bittiyse App.jsx giriş ekranına döner.
    const isLoginRequest = path.startsWith('/api/auth/');
    if (response.status === 401 && !isLoginRequest) window.dispatchEvent(new Event('gym:signed-out'));
    throw createError(response.status, data);
  }
  if (data === null) throw new ApiError('API beklenen JSON yanıtını döndürmedi.', response.status);
  return data;
}

async function send(method, path, body, signal) {
  const timeout = AbortSignal.timeout(TIMEOUT);
  const options = {
    method,
    credentials: 'include', // yönetici oturum çerezi de gönderilir
    headers: { Accept: 'application/json' },
    signal: signal ? AbortSignal.any([signal, timeout]) : timeout,
  };
  if (body !== undefined) {
    options.headers['Content-Type'] = 'application/json';
    options.body = JSON.stringify(body);
  }

  try {
    return await fetch(API_URL + path, options);
  } catch (error) {
    if (signal?.aborted) throw error; // sayfa değişti, istek bilerek iptal edildi
    if (method === 'GET') throw new ApiError('API’ye ulaşılamadı. API kapalı olabilir; bağlantıyı ve CORS ayarını kontrol edin.');
    throw new ApiError('API yanıtı alınamadı. İşlem kaydedilmiş olabilir; yeniden göndermeden önce listeyi yenileyerek kontrol edin.');
  }
}

function createError(status, data) {
  const message = data?.detail || data?.title || DEFAULT_MESSAGES[status] || 'API isteği tamamlanamadı.';
  const details = data?.errors ? Object.values(data.errors).flat() : [];
  return new ApiError(message, status, details);
}
