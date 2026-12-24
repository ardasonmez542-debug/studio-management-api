// Sayfalarda tekrar eden küçük parçalar.
import { useEffect, useState } from 'react';
import { searchKey } from '../api.js';
import Icon from './Icon.jsx';

const STATUS = { active: 'Aktif', upcoming: 'Başlayacak', expired: 'Süresi doldu', none: 'Üyelik yok', cancelled: 'İptal', archived: 'Arşivde' };
export function Status({ value }) {
  return <span className={`status ${value}`}>{STATUS[value]}</span>;
}
export const memberStatus = (member) => (member.isActive ? member.status : 'archived');

export function Seats({ booked, capacity }) {
  return <span className="seats"><span className="seat-bar"><span style={{ width: `${Math.min(100, (booked / capacity) * 100)}%` }} /></span>{booked === capacity ? 'Dolu' : `${booked}/${capacity}`}</span>;
}

// Geri alınamayan işler ikinci bir tıklama ister.
export function ConfirmButton({ children, question, onConfirm, className = 'button secondary' }) {
  const [asking, setAsking] = useState(false);
  const [busy, setBusy] = useState(false);
  if (!asking) return <button type="button" className={className} onClick={() => setAsking(true)}>{children}</button>;
  return <span className="confirm" role="group" aria-label={question}><span>{question}</span>
    <button type="button" autoFocus className="button danger" disabled={busy} onClick={async () => { setBusy(true); try { await onConfirm(); } finally { setBusy(false); setAsking(false); } }}>Evet</button>
    <button type="button" className="button secondary" onClick={() => setAsking(false)}>Hayır</button></span>;
}

// notify('...') herhangi bir sayfadan kısa bir bilgi gösterir.
export const notify = (text) => window.dispatchEvent(new CustomEvent('gym:notice', { detail: text }));
export function Notice() {
  const [text, setText] = useState('');
  useEffect(() => {
    let timer;
    const show = (event) => { setText(event.detail); clearTimeout(timer); timer = setTimeout(() => setText(''), 4000); };
    window.addEventListener('gym:notice', show);
    return () => { window.removeEventListener('gym:notice', show); clearTimeout(timer); };
  }, []);
  return <div className="notice" role="status">{text && <p><Icon name="check" />{text}</p>}</div>;
}

export const findMembers = (members, query) => {
  const key = searchKey(query.trim());
  const digits = query.replace(/\D/g, '');
  return members.filter((x) => searchKey(x.name).includes(key) || (digits.length >= 3 && x.phone.replace(/\D/g, '').includes(digits)));
};

// Ad veya telefonla üye bulur; her sonucun yanında tek bir işlem düğmesi vardır.
export function MemberPicker({ members, action, onPick, autoFocus, label = 'Üye ara', limit = 6 }) {
  const [query, setQuery] = useState('');
  const [busy, setBusy] = useState(false);
  const found = query.trim().length < 2 ? [] : findMembers(members, query);
  return <div className="picker">
    <label className="search"><span className="visually-hidden">{label}</span><Icon name="search" /><input type="search" autoFocus={autoFocus} autoComplete="off" placeholder="Ad veya telefon yazın" value={query} onChange={(e) => setQuery(e.target.value)} /></label>
    {query.trim().length >= 2 && found.length === 0 && <p className="muted" role="status">Bu aramayla eşleşen üye yok.</p>}
    <ul className="rows">{found.slice(0, limit).map((member) => <li key={member.id}>
      <span className="grow"><strong>{member.name}</strong><small>{member.phone || 'Telefon yok'}</small></span><Status value={memberStatus(member)} />
      <button type="button" className="button primary" disabled={busy} onClick={async () => { setBusy(true); try { if (await onPick(member) !== false) setQuery(''); } finally { setBusy(false); } }}>{action}<span className="visually-hidden"> {member.name}</span></button>
    </li>)}</ul>
    {found.length > limit && <p className="muted">{found.length - limit} sonuç daha var, aramayı daraltın.</p>}
  </div>;
}
