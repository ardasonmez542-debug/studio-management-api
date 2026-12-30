// Sağdan açılan panel. Esc, dış alan ve kapatma düğmesi paneli kapatır.
import { useEffect, useRef } from 'react';
import Icon from './Icon.jsx';

export default function Drawer({ title, onClose, children }) {
  const ref = useRef(null);

  useEffect(() => {
    const dialog = ref.current;
    dialog.showModal(); // arkadaki sayfayı etkisiz yapar
    return () => dialog.close();
  }, []);

  function handleEscape(event) {
    event.preventDefault();
    onClose();
  }
  function handleMouseDown(event) {
    const clickedOutside = event.target === ref.current;
    if (clickedOutside) onClose();
  }

  return (
    <dialog ref={ref} className="drawer" aria-labelledby="drawer-title" onCancel={handleEscape} onMouseDown={handleMouseDown}>
      <div className="drawer-body">
        <div className="drawer-heading">
          <h2 id="drawer-title">{title}</h2>
          <button type="button" className="icon-button" aria-label="Paneli kapat" onClick={onClose}>
            <Icon name="close" />
          </button>
        </div>
        {children}
      </div>
    </dialog>
  );
}
