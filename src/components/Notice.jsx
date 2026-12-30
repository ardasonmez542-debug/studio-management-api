// Ekranın altında 4 saniye görünen kısa bilgi. Her sayfa notify('...') ile gösterebilir.
import { useEffect, useState } from 'react';
import Icon from './Icon.jsx';

export function notify(text) {
  window.dispatchEvent(new CustomEvent('gym:notice', { detail: text }));
}

export default function Notice() {
  const [text, setText] = useState('');

  useEffect(() => {
    let timer;
    const show = (event) => {
      setText(event.detail);
      clearTimeout(timer);
      timer = setTimeout(() => setText(''), 4000);
    };
    window.addEventListener('gym:notice', show);
    return () => {
      window.removeEventListener('gym:notice', show);
      clearTimeout(timer);
    };
  }, []);

  return <div className="notice" role="status">{text && <p><Icon name="check" />{text}</p>}</div>;
}
