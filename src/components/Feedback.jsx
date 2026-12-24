// Yükleme, hata, boş liste ve veri hazır durumlarını ekranda ayırır.
export function ErrorMessage({ error, retry }) {
  if (!error) return null;
  return <div className="feedback error" role="alert"><strong>{{ 0: 'Bağlantı sorunu', 400: 'Bilgileri kontrol edin', 401: 'Giriş yapılamadı', 409: 'İşlem yapılamadı' }[error.status] || `İstek tamamlanamadı (${error.status})`}</strong><p>{error.message}</p>{error.details?.length > 0 && <ul>{error.details.map((text, i) => <li key={i}>{text}</li>)}</ul>}{retry && <button className="button secondary" onClick={retry}>Tekrar dene</button>}</div>;
}
export function Resource({ resource, children, empty = 'Henüz kayıt bulunmuyor.' }) {
  if (resource.loading && resource.data === null) return <div className="feedback loading" role="status"><span className="spinner" /> Veriler yükleniyor…</div>;
  if (resource.error) return <ErrorMessage error={resource.error} retry={resource.reload} />;
  if (Array.isArray(resource.data) && resource.data.length === 0) return <div className="feedback empty" role="status"><strong>Kayıt bulunamadı</strong><p>{empty}</p></div>;
  return resource.data !== null ? children(resource.data) : null;
}
export function PageHeading({ title, description, children }) {
  return <div className="page-heading"><div><h1>{title}</h1>{description && <p className="muted">{description}</p>}</div><div className="heading-actions">{children}</div></div>;
}
