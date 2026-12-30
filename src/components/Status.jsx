// Üyelik durumunu renkli etiketle gösterir.
const LABELS = {
  active: 'Aktif',
  upcoming: 'Başlayacak',
  expired: 'Süresi doldu',
  none: 'Üyelik yok',
  cancelled: 'İptal',
  archived: 'Arşivde',
};

export default function Status({ value }) {
  return <span className={`status ${value}`}>{LABELS[value]}</span>;
}
