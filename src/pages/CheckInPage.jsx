// Resepsiyon ekranı: üyeyi bul, tek tıkla girişini kaydet.
import { useState } from 'react';
import useResource from '../hooks/useResource.js';
import { clock } from '../api.js';
import { ErrorMessage, PageHeading, Resource } from '../components/Feedback.jsx';
import { ConfirmButton, MemberPicker, notify } from '../components/Bits.jsx';
import { createCheckIn, deleteCheckIn, getCheckIns, getMembers } from '../services/member.service.js';

export default function CheckInPage() {
  const members = useResource(getMembers);
  const today = useResource(getCheckIns);
  const [error, setError] = useState(null);
  async function run(work, text) {
    setError(null);
    try { await work(); notify(text); today.reload(); return true; } catch (failure) { setError(failure); return false; }
  }
  return <>
    <PageHeading title="Giriş Kaydı" description="Geçerli üyeliği olan her üye için günde bir giriş kaydedilir." />
    <div className="split">
      <section className="panel"><h2>Üyeyi bul</h2>
        <Resource resource={members}>{(data) => <MemberPicker autoFocus action="Giriş yap" members={data.filter((x) => x.isActive)}
          onPick={(member) => run(() => createCheckIn(member.id), `${member.name} giriş yaptı.`)} />}</Resource>
        <ErrorMessage error={error} />
      </section>
      <section className="panel"><div className="panel-heading"><h2>Bugün gelenler</h2>{today.data && <span className="muted">{today.data.length} kişi</span>}</div>
        <Resource resource={today} empty="Bugün henüz giriş yok.">{(data) => <ul className="rows">{data.map((x) => <li key={x.id}><time>{clock(x.at)}</time><a className="grow" href={`#members/${x.memberId}`}><strong>{x.member}</strong></a>
          <ConfirmButton className="button quiet" question="Giriş silinsin mi?" onConfirm={() => run(() => deleteCheckIn(x.id), 'Giriş silindi.')}>Geri al</ConfirmButton></li>)}</ul>}</Resource>
      </section>
    </div>
  </>;
}
