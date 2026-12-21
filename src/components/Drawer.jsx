// Formu sayfanın sağından açılan panelde gösterir; Esc, dış alan ve düğme paneli kapatır.
import { useEffect, useRef } from 'react';
import Icon from './Icon.jsx';

export default function Drawer({ title, onClose, children }) {
  const ref = useRef(null);
  useEffect(() => {
    const dialog = ref.current;
    // showModal odağı panelde tutar ve arkadaki sayfayı etkisiz yapar.
    dialog.showModal();
    return () => dialog.close();
  }, []);
  return <dialog ref={ref} className="drawer" aria-labelledby="drawer-title"
    onCancel={(event) => { event.preventDefault(); onClose(); }}
    onMouseDown={(event) => { if (event.target === ref.current) onClose(); }}>
    <div className="drawer-body">
      <div className="drawer-heading">
        <h2 id="drawer-title">{title}</h2>
        <button type="button" className="icon-button" aria-label="Paneli kapat" onClick={onClose}><Icon name="close" /></button>
      </div>
      {children}
    </div>
  </dialog>;
}
