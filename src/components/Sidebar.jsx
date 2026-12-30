// Soldaki menü.
import Icon from './Icon.jsx';
import { GYM_NAME } from '../gym.js';

const MAIN_PAGES = [
  { id: 'home', label: 'Genel Bakış', icon: 'home' },
  { id: 'check-in', label: 'Giriş Kaydı', icon: 'door' },
  { id: 'members', label: 'Üyeler', icon: 'members' },
  { id: 'sessions', label: 'Ders Programı', icon: 'calendar' },
  { id: 'payments', label: 'Ödemeler', icon: 'dues' },
];
const MANAGEMENT_PAGES = [
  { id: 'plans', label: 'Paketler', icon: 'plans' },
  { id: 'trainers', label: 'Eğitmenler', icon: 'trainers' },
  { id: 'rooms', label: 'Salonlar', icon: 'rooms' },
  { id: 'class-types', label: 'Ders Türleri', icon: 'lessons' },
];

// Tarayıcı sekmesinin başlığı da buradan okunur.
export function pageLabel(page) {
  return [...MAIN_PAGES, ...MANAGEMENT_PAGES].find((item) => item.id === page)?.label;
}

export default function Sidebar({ page, admin, open, onNavigate, onLogout }) {
  const showLink = (item) => (
    <a key={item.id} href={`#${item.id}`} aria-current={page === item.id ? 'page' : undefined} onClick={onNavigate}>
      <Icon name={item.icon} />
      {item.label}
    </a>
  );

  return (
    <aside className={open ? 'sidebar open' : 'sidebar'} id="sidebar">
      <a className="brand" href="#home" onClick={onNavigate}>
        <span className="brand-mark"><Icon name="gym" size={22} /></span>
        {GYM_NAME}
      </a>
      <nav aria-label="Ana menü">
        <div className="nav-group">{MAIN_PAGES.map(showLink)}</div>
        <div className="nav-group">
          <h2>Yönetim</h2>
          {MANAGEMENT_PAGES.map(showLink)}
        </div>
      </nav>
      <div className="sidebar-user">
        <span><small>Yönetici</small>{admin.username}</span>
        <button type="button" className="icon-button" onClick={onLogout} aria-label="Çıkış yap" title="Çıkış yap">
          <Icon name="logout" />
        </button>
      </div>
    </aside>
  );
}
