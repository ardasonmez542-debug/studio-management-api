// Yönetici girişini denetler ve adresin # sonrasına göre sayfayı seçer.
import { useEffect, useState } from 'react';
import Sidebar, { navigation } from './components/Sidebar.jsx';
import Icon from './components/Icon.jsx';
import { Notice } from './components/Bits.jsx';
import { ErrorMessage } from './components/Feedback.jsx';
import { GYM_NAME } from './gym.js';
import { getCurrentAdmin, logout } from './services/auth.service.js';
import LoginPage from './pages/LoginPage.jsx';
import HomePage from './pages/HomePage.jsx';
import CheckInPage from './pages/CheckInPage.jsx';
import MembersPage from './pages/MembersPage.jsx';
import MemberPage from './pages/MemberPage.jsx';
import SessionsPage from './pages/SessionsPage.jsx';
import PaymentsPage from './pages/PaymentsPage.jsx';
import CatalogPage from './pages/CatalogPage.jsx';

const pages = { home: HomePage, 'check-in': CheckInPage, members: MembersPage, sessions: SessionsPage, payments: PaymentsPage };
const catalogs = ['plans', 'trainers', 'rooms', 'class-types'];
const currentRoute = () => window.location.hash.slice(1) || 'home';

export default function App() {
  const [route, setRoute] = useState(currentRoute);
  const [menuOpen, setMenuOpen] = useState(false);
  // undefined: henüz sorulmadı, null: giriş yok
  const [admin, setAdmin] = useState(undefined);
  const [error, setError] = useState(null);

  const checkSession = () => {
    setError(null);
    getCurrentAdmin().then(setAdmin).catch((failure) => (failure.status === 401 ? setAdmin(null) : setError(failure)));
  };
  useEffect(() => {
    const navigate = () => { setRoute(currentRoute()); window.scrollTo(0, 0); };
    const signedOut = () => setAdmin(null);
    window.addEventListener('hashchange', navigate);
    window.addEventListener('gym:signed-out', signedOut);
    checkSession();
    return () => { window.removeEventListener('hashchange', navigate); window.removeEventListener('gym:signed-out', signedOut); };
  }, []);

  const [page, param] = route.split('/');
  const label = navigation.flatMap((x) => x.items).find(([id]) => id === page)?.[1];
  useEffect(() => { document.title = `${admin ? label || 'Sayfa bulunamadı' : 'Yönetici girişi'} · ${GYM_NAME}`; }, [label, admin]);

  if (error) return <div className="centered"><ErrorMessage error={error} retry={checkSession} /></div>;
  if (admin === undefined) return <div className="centered" role="status">Panel açılıyor…</div>;
  if (admin === null) return <LoginPage onLogin={setAdmin} />;

  const Page = pages[page];
  let content;
  if (page === 'members' && /^\d+$/.test(param || '')) content = <MemberPage key={param} id={Number(param)} />;
  else if (Page) content = <Page key={route} param={param} />;
  else if (catalogs.includes(page)) content = <CatalogPage key={page} kind={page} />;
  else content = <div className="feedback"><strong>Sayfa bulunamadı</strong><p><a className="link" href="#home">Genel Bakış’a dön</a></p></div>;

  return <div className="shell">
    <header className="mobile-bar"><button type="button" className="icon-button" aria-label="Menü" aria-expanded={menuOpen} aria-controls="sidebar" onClick={() => setMenuOpen((x) => !x)}><Icon name={menuOpen ? 'close' : 'menu'} /></button><span>{GYM_NAME}</span></header>
    <Sidebar page={page} admin={admin} open={menuOpen} onNavigate={() => setMenuOpen(false)}
      onLogout={() => logout().then(() => setAdmin(null)).catch(setError)} />
    <main>{content}</main>
    <Notice />
  </div>;
}
