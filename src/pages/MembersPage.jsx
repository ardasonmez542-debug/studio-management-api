// Üye listesi: arama, filtre ve yeni üye formu.
import { useState } from 'react';
import useResource from '../hooks/useResource.js';
import { money, shortDate } from '../format.js';
import { PageHeading, Resource } from '../components/Feedback.jsx';
import Drawer from '../components/Drawer.jsx';
import EditForm from '../components/EditForm.jsx';
import Icon from '../components/Icon.jsx';
import { notify } from '../components/Notice.jsx';
import Status from '../components/Status.jsx';
import { findMembers, memberBody, memberFields, memberStatus } from '../components/member/memberHelpers.js';
import { createMember, getMembers } from '../services/member.service.js';

const FILTERS = [
  { id: 'all', label: 'Tümü', test: (member) => member.isActive },
  { id: 'active', label: 'Aktif', test: (member) => member.isActive && member.status === 'active' },
  { id: 'inactive', label: 'Üyeliği olmayan', test: (member) => member.isActive && member.status !== 'active' },
  { id: 'debt', label: 'Borcu olan', test: (member) => member.balance > 0 },
  { id: 'archived', label: 'Arşiv', test: (member) => !member.isActive },
];

function MemberTable({ members }) {
  if (members.length === 0) {
    return (
      <div className="feedback">
        <strong>Eşleşen üye yok</strong>
        <p>Aramayı veya filtreyi değiştirin.</p>
      </div>
    );
  }
  return (
    <div className="table-panel">
      <table className="stack-table">
        <thead>
          <tr><th>Üye</th><th>Durum</th><th>Paket</th><th>Bitiş</th><th className="num">Borç</th></tr>
        </thead>
        <tbody>
          {members.map((member) => (
            <tr key={member.id}>
              <td>
                <a className="row-link" href={`#members/${member.id}`}><strong>{member.name}</strong></a>
                <small>{member.phone}</small>
              </td>
              <td data-label="Durum"><Status value={memberStatus(member)} /></td>
              <td data-label="Paket">{member.membership?.plan || '-'}</td>
              <td data-label="Bitiş">{member.membership ? shortDate(member.membership.endsOn) : '-'}</td>
              <td data-label="Borç" className="num">{member.balance > 0 ? <strong>{money(member.balance)}</strong> : '-'}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

function NewMemberDrawer() {
  async function save(values) {
    const member = await createMember(memberBody(values));
    notify(`${member.name} eklendi. Şimdi paket satabilirsiniz.`);
    window.location.hash = `members/${member.id}`;
  }

  return (
    <Drawer title="Yeni üye" onClose={() => { window.location.hash = 'members'; }}>
      <EditForm label="Üyeyi kaydet" initial={{ name: '', phone: '', email: '', notes: '' }} fields={memberFields} onSave={save} />
    </Drawer>
  );
}

export default function MembersPage({ isAdding }) {
  const members = useResource(getMembers);
  const [query, setQuery] = useState('');
  const [filterId, setFilterId] = useState('all');
  const filter = FILTERS.find((item) => item.id === filterId);

  return (
    <>
      <PageHeading title="Üyeler">
        <a className="button primary" href="#members/new"><Icon name="plus" />Yeni üye</a>
      </PageHeading>

      <Resource resource={members} empty="İlk üyeyi Yeni üye düğmesiyle ekleyin.">
        {(allMembers) => (
          <>
            <div className="toolbar">
              <label className="search">
                <span className="visually-hidden">Üye ara</span>
                <Icon name="search" />
                <input type="search" placeholder="Ad veya telefon" value={query} onChange={(event) => setQuery(event.target.value)} />
              </label>
              <div className="segments" role="group" aria-label="Üye filtresi">
                {FILTERS.map(({ id, label, test }) => (
                  <button key={id} type="button" aria-pressed={filterId === id} onClick={() => setFilterId(id)}>
                    {label} <span>{allMembers.filter(test).length}</span>
                  </button>
                ))}
              </div>
            </div>
            <MemberTable members={findMembers(allMembers.filter(filter.test), query)} />
          </>
        )}
      </Resource>

      {isAdding && <NewMemberDrawer />}
    </>
  );
}
