// Ortak menü ve alt bilgiyi korur; children içine o anki sayfa gelir.
import { useEffect, useRef, useState } from 'react';
import TopNav from '../components/TopNav.jsx';
import AppFooter from '../components/AppFooter.jsx';

export default function DashboardLayout({ page, children }) {
  const [menuOpen, setMenuOpen] = useState(false);
  const contentRef = useRef(null);

  useEffect(() => {
    if (!menuOpen) return;
    function handleKey(event) {
      if (event.key !== 'Escape') return;
      setMenuOpen(false);
      document.getElementById('menu-toggle')?.focus();
    }
    window.addEventListener('keydown', handleKey);
    return () => window.removeEventListener('keydown', handleKey);
  }, [menuOpen]);

  return <div className="app-shell">
    <a className="skip-link" href="#main-content" onClick={(event) => {
      event.preventDefault();
      contentRef.current?.focus();
    }}>İçeriğe geç</a>
    <TopNav page={page} open={menuOpen} toggleMenu={() => setMenuOpen((open) => !open)} onNavigate={() => {
      if (!menuOpen) return;
      setMenuOpen(false);
      contentRef.current?.focus();
    }} />
    <main ref={contentRef} id="main-content" tabIndex={-1}>{children}</main>
    <AppFooter />
  </div>;
}
