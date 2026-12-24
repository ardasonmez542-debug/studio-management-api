import Icon from './Icon.jsx';
import { GYM_NAME } from '../gym.js';

// [adres, başlık, simge] - App.jsx de sayfa başlığını buradan okur.
export const navigation = [
  { items: [['home', 'Genel Bakış', 'home'], ['check-in', 'Giriş Kaydı', 'door'], ['members', 'Üyeler', 'members'], ['sessions', 'Ders Programı', 'calendar'], ['payments', 'Ödemeler', 'dues']] },
  { title: 'Yönetim', items: [['plans', 'Paketler', 'plans'], ['trainers', 'Eğitmenler', 'trainers'], ['rooms', 'Salonlar', 'rooms'], ['class-types', 'Ders Türleri', 'lessons']] },
];

export default function Sidebar({ page, admin, open, onNavigate, onLogout }) {
  return <aside className={`sidebar${open ? ' open' : ''}`} id="sidebar">
    <a className="brand" href="#home" onClick={onNavigate}><span className="brand-mark"><Icon name="gym" size={22} /></span>{GYM_NAME}</a>
    <nav aria-label="Ana menü">
      {navigation.map((group, i) => <div key={i} className="nav-group">
        {group.title && <h2>{group.title}</h2>}
        {group.items.map(([id, label, icon]) => <a key={id} href={`#${id}`} aria-current={page === id ? 'page' : undefined} onClick={onNavigate}><Icon name={icon} />{label}</a>)}
      </div>)}
    </nav>
    <div className="sidebar-user"><span><small>Yönetici</small>{admin.username}</span><button type="button" className="icon-button" onClick={onLogout} aria-label="Çıkış yap" title="Çıkış yap"><Icon name="logout" /></button></div>
  </aside>;
}
