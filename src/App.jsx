// Uygulamanın iskeleti: yönetici girişini denetler, menüyü ve adrese uygun sayfayı gösterir.
import { useEffect, useState } from 'react';
import Sidebar, { pageLabel } from './components/Sidebar.jsx';
import Icon from './components/Icon.jsx';
import Notice from './components/Notice.jsx';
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

// Sayfa, adresin # işaretinden sonraki bölümüdür: #members, #members/12, #sessions
const currentRoute = () => window.location.hash.slice(1) || 'home';

function CurrentPage({ route }) {
  const [page, param] = route.split('/');

  if (page === 'home') return <HomePage />;
  if (page === 'check-in') return <CheckInPage />;
  if (page === 'members') {
    const isMemberId = /^\d+$/.test(param);
    return isMemberId ? <MemberPage id={Number(param)} /> : <MembersPage isAdding={param === 'new'} />;
  }
  if (page === 'sessions') return <SessionsPage />;
  if (page === 'payments') return <PaymentsPage />;
  if (['plans', 'trainers', 'rooms', 'class-types'].includes(page)) return <CatalogPage kind={page} />;

  return (
    <div className="feedback">
      <strong>Sayfa bulunamadı</strong>
      <p><a className="link" href="#home">Genel Bakış’a dön</a></p>
    </div>
  );
}

export default function App() {
  const [route, setRoute] = useState(currentRoute);
  const [menuOpen, setMenuOpen] = useState(false);
  const [admin, setAdmin] = useState(undefined); // undefined: henüz sorulmadı, null: giriş yok
  const [error, setError] = useState(null);

  // Sayfa açılınca API'ye "oturum açık mı?" diye sorulur.
  async function checkSession() {
    setError(null);
    try {
      setAdmin(await getCurrentAdmin());
    } catch (failure) {
      if (failure.status === 401) setAdmin(null);
      else setError(failure);
    }
  }

  async function signOut() {
    try {
      await logout();
      setAdmin(null);
    } catch (failure) {
      setError(failure);
    }
  }

  useEffect(() => {
    const showRoute = () => {
      setRoute(currentRoute());
      window.scrollTo(0, 0);
    };
    const showLogin = () => setAdmin(null);

    window.addEventListener('hashchange', showRoute);
    window.addEventListener('gym:signed-out', showLogin); // api.js, oturum bitince gönderir
    checkSession();
    return () => {
      window.removeEventListener('hashchange', showRoute);
      window.removeEventListener('gym:signed-out', showLogin);
    };
  }, []);

  const page = route.split('/')[0];
  const title = admin ? pageLabel(page) || 'Sayfa bulunamadı' : 'Yönetici girişi';
  useEffect(() => {
    document.title = `${title} · ${GYM_NAME}`;
  }, [title]);

  if (error) return <div className="centered"><ErrorMessage error={error} retry={checkSession} /></div>;
  if (admin === undefined) return <div className="centered" role="status">Panel açılıyor…</div>;
  if (admin === null) return <LoginPage onLogin={setAdmin} />;

  return (
    <div className="shell">
      <header className="mobile-bar">
        <button type="button" className="icon-button" aria-label="Menü" aria-expanded={menuOpen} aria-controls="sidebar" onClick={() => setMenuOpen(!menuOpen)}>
          <Icon name={menuOpen ? 'close' : 'menu'} />
        </button>
        <span>{GYM_NAME}</span>
      </header>
      <Sidebar page={page} admin={admin} open={menuOpen} onNavigate={() => setMenuOpen(false)} onLogout={signOut} />
      <main>
        <CurrentPage key={route} route={route} />
      </main>
      <Notice />
    </div>
  );
}
