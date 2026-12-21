// Üst menüyü gösterir; dar ekranda bağlantılar düğmeyle açılan listeye dönüşür.
import Icon from './Icon.jsx';

const groups = [
  { label: 'Günlük işler', links: [
    ['home', 'Genel Bakış', 'home'], ['sessions', 'Ders Programı', 'calendar'],
    ['members', 'Üyeler', 'members'], ['registrations', 'Ders Kayıtları', 'check'], ['dues', 'Aidatlar', 'dues'],
  ] },
  { label: 'Stüdyo', links: [
    ['rooms', 'Salonlar', 'rooms'], ['trainers', 'Eğitmenler', 'trainers'], ['lessons', 'Ders Türleri', 'lessons'],
  ] },
];

export const navigation = groups.flatMap((group) => group.links);

export default function TopNav({ page, open, onNavigate, toggleMenu }) {
  return <header className="top-nav">
    <a className="brand" href="#home" onClick={onNavigate}>
      <svg width="34" height="26" viewBox="0 0 34 26" aria-hidden="true">
        <rect width="34" height="6" rx="3" fill="#e23b2e" /><rect y="10" width="24" height="6" rx="3" fill="#ffcf33" /><rect y="20" width="14" height="6" rx="3" fill="#fff" />
      </svg>
      Studio
    </a>
    <button id="menu-toggle" type="button" className="menu-button" aria-expanded={open} aria-controls="main-navigation" onClick={toggleMenu}>
      <Icon name={open ? 'close' : 'menu'} /> Menü
    </button>
    <nav id="main-navigation" aria-label="Ana menü" className={open ? 'is-open' : ''}>
      {groups.map(({ label, links }) => <div className="nav-group" role="group" aria-label={label} key={label}>
        {links.map(([id, linkLabel, icon]) => <a key={id} href={`#${id}`} onClick={onNavigate} aria-current={page === id ? 'page' : undefined}>
          <Icon name={icon} size={18} />{linkLabel}
        </a>)}
      </div>)}
    </nav>
  </header>;
}
