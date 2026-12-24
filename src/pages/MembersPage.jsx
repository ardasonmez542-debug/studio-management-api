import { useState } from 'react';
import useResource from '../hooks/useResource.js';
import { money, shortDate } from '../api.js';
import { PageHeading, Resource } from '../components/Feedback.jsx';
import { findMembers, memberStatus, notify, Status } from '../components/Bits.jsx';
import Drawer from '../components/Drawer.jsx';
import EditForm from '../components/EditForm.jsx';
import Icon from '../components/Icon.jsx';
import { memberBody, memberFields } from '../components/memberFields.js';
import { createMember, getMembers } from '../services/member.service.js';

const filters = [['all', 'Tümü', (x) => x.isActive], ['active', 'Aktif', (x) => x.isActive && x.status === 'active'],
  ['inactive', 'Üyeliği olmayan', (x) => x.isActive && x.status !== 'active'], ['debt', 'Borcu olan', (x) => x.balance > 0], ['archived', 'Arşiv', (x) => !x.isActive]];

export default function MembersPage({ param }) {
  const members = useResource(getMembers);
  const [query, setQuery] = useState('');
  const [filter, setFilter] = useState('all');
  return <>
    <PageHeading title="Üyeler"><a className="button primary" href="#members/new"><Icon name="plus" />Yeni üye</a></PageHeading>
    <Resource resource={members} empty="İlk üyeyi Yeni üye düğmesiyle ekleyin.">{(data) => {
      const rows = findMembers(data.filter(filters.find(([id]) => id === filter)[2]), query);
      return <>
        <div className="toolbar">
          <label className="search"><span className="visually-hidden">Üye ara</span><Icon name="search" /><input type="search" placeholder="Ad veya telefon" value={query} onChange={(e) => setQuery(e.target.value)} /></label>
          <div className="segments" role="group" aria-label="Üye filtresi">{filters.map(([id, label, test]) => <button key={id} type="button" aria-pressed={filter === id} onClick={() => setFilter(id)}>{label} <span>{data.filter(test).length}</span></button>)}</div>
        </div>
        {rows.length === 0 ? <div className="feedback"><strong>Eşleşen üye yok</strong><p>Aramayı veya filtreyi değiştirin.</p></div>
          : <div className="table-panel"><table className="stack-table"><thead><tr><th>Üye</th><th>Durum</th><th>Paket</th><th>Bitiş</th><th className="num">Borç</th></tr></thead>
            <tbody>{rows.map((x) => <tr key={x.id}><td><a className="row-link" href={`#members/${x.id}`}><strong>{x.name}</strong></a><small>{x.phone}</small></td><td data-label="Durum"><Status value={memberStatus(x)} /></td><td data-label="Paket">{x.membership?.plan || '-'}</td><td data-label="Bitiş">{x.membership ? shortDate(x.membership.endsOn) : '-'}</td><td data-label="Borç" className="num">{x.balance > 0 ? <strong>{money(x.balance)}</strong> : '-'}</td></tr>)}</tbody></table></div>}
      </>;
    }}</Resource>
    {param === 'new' && <Drawer title="Yeni üye" onClose={() => { window.location.hash = 'members'; }}>
      <EditForm label="Üyeyi kaydet" initial={{ name: '', phone: '', email: '', notes: '' }} fields={memberFields} onSave={async (values) => {
        const member = await createMember(memberBody(values));
        notify(`${member.name} eklendi. Şimdi paket satabilirsiniz.`);
        window.location.hash = `members/${member.id}`;
      }} />
    </Drawer>}
  </>;
}
