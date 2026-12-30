// Yükleniyor, hata ve boş liste durumları ile sayfa başlığı.
const ERROR_TITLES = {
  0: 'Bağlantı sorunu',
  400: 'Bilgileri kontrol edin',
  401: 'Giriş yapılamadı',
  409: 'İşlem yapılamadı',
};

export function ErrorMessage({ error, retry }) {
  if (!error) return null;
  const details = error.details || [];
  return (
    <div className="feedback error" role="alert">
      <strong>{ERROR_TITLES[error.status] || `İstek tamamlanamadı (${error.status})`}</strong>
      <p>{error.message}</p>
      {details.length > 0 && <ul>{details.map((text) => <li key={text}>{text}</li>)}</ul>}
      {retry && <button className="button secondary" onClick={retry}>Tekrar dene</button>}
    </div>
  );
}

// useResource sonucunu gösterir: önce "yükleniyor", sonra hata veya veri.
// allowEmpty: liste boşsa da içerik gösterilir.
export function Resource({ resource, children, empty = 'Henüz kayıt bulunmuyor.', allowEmpty = false }) {
  if (resource.loading) {
    return <div className="feedback loading" role="status"><span className="spinner" /> Veriler yükleniyor…</div>;
  }
  if (resource.error) {
    return <ErrorMessage error={resource.error} retry={resource.reload} />;
  }
  const isEmptyList = Array.isArray(resource.data) && resource.data.length === 0;
  if (isEmptyList && !allowEmpty) {
    return (
      <div className="feedback empty" role="status">
        <strong>Kayıt bulunamadı</strong>
        <p>{empty}</p>
      </div>
    );
  }
  return children(resource.data);
}

export function PageHeading({ title, description, children }) {
  return (
    <div className="page-heading">
      <div>
        <h1>{title}</h1>
        {description && <p className="muted">{description}</p>}
      </div>
      <div className="heading-actions">{children}</div>
    </div>
  );
}
