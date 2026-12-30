// Ad veya telefonla üye bulur; her sonucun yanında tek bir işlem düğmesi vardır.
import { useState } from 'react';
import Icon from '../Icon.jsx';
import Status from '../Status.jsx';
import { findMembers, memberStatus } from './memberHelpers.js';

export default function MemberPicker({ members, action, onPick, autoFocus, label = 'Üye ara', limit = 6 }) {
  const [query, setQuery] = useState('');
  const [busy, setBusy] = useState(false);
  const isSearching = query.trim().length >= 2;
  const found = isSearching ? findMembers(members, query) : [];

  async function pick(member) {
    setBusy(true);
    const succeeded = await onPick(member);
    if (succeeded) setQuery('');
    setBusy(false);
  }

  return (
    <div className="picker">
      <label className="search">
        <span className="visually-hidden">{label}</span>
        <Icon name="search" />
        <input type="search" autoFocus={autoFocus} autoComplete="off" placeholder="Ad veya telefon yazın" value={query} onChange={(event) => setQuery(event.target.value)} />
      </label>
      {isSearching && found.length === 0 && <p className="muted" role="status">Bu aramayla eşleşen üye yok.</p>}
      <ul className="rows">
        {found.slice(0, limit).map((member) => (
          <li key={member.id}>
            <span className="grow">
              <strong>{member.name}</strong>
              <small>{member.phone || 'Telefon yok'}</small>
            </span>
            <Status value={memberStatus(member)} />
            <button type="button" className="button primary" disabled={busy} onClick={() => pick(member)}>
              {action}<span className="visually-hidden"> {member.name}</span>
            </button>
          </li>
        ))}
      </ul>
      {found.length > limit && <p className="muted">{found.length - limit} sonuç daha var, aramayı daraltın.</p>}
    </div>
  );
}
