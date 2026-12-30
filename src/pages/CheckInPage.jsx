// Resepsiyon ekranı: üyeyi bul, tek tıkla girişini kaydet.
import { useState } from 'react';
import useResource from '../hooks/useResource.js';
import { clock } from '../format.js';
import { ErrorMessage, PageHeading, Resource } from '../components/Feedback.jsx';
import ConfirmButton from '../components/ConfirmButton.jsx';
import MemberPicker from '../components/member/MemberPicker.jsx';
import { notify } from '../components/Notice.jsx';
import Rows from '../components/Rows.jsx';
import { createCheckIn, deleteCheckIn, getCheckIns, getMembers } from '../services/member.service.js';

export default function CheckInPage() {
  const members = useResource(getMembers);
  const checkIns = useResource(getCheckIns);
  const [error, setError] = useState(null);

  // İşlemi yapar; başarılıysa bilgi verip listeyi yeniler, değilse hatayı gösterir.
  async function run(work, message) {
    setError(null);
    try {
      await work();
      notify(message);
      checkIns.reload();
      return true;
    } catch (failure) {
      setError(failure);
      return false;
    }
  }

  return (
    <>
      <PageHeading title="Giriş Kaydı" description="Geçerli üyeliği olan her üye için günde bir giriş kaydedilir." />
      <div className="split">
        <section className="panel">
          <h2>Üyeyi bul</h2>
          <Resource resource={members}>
            {(allMembers) => (
              <MemberPicker
                autoFocus
                action="Giriş yap"
                members={allMembers.filter((member) => member.isActive)}
                onPick={(member) => run(() => createCheckIn(member.id), `${member.name} giriş yaptı.`)}
              />
            )}
          </Resource>
          <ErrorMessage error={error} />
        </section>

        <section className="panel">
          <div className="panel-heading">
            <h2>Bugün gelenler</h2>
            {checkIns.data && <span className="muted">{checkIns.data.length} kişi</span>}
          </div>
          <Resource resource={checkIns} empty="Bugün henüz giriş yok.">
            {(today) => (
              <Rows items={today}>
                {(checkIn) => (
                  <>
                    <time>{clock(checkIn.at)}</time>
                    <a className="grow" href={`#members/${checkIn.memberId}`}><strong>{checkIn.member}</strong></a>
                    <ConfirmButton className="button quiet" question="Giriş silinsin mi?" onConfirm={() => run(() => deleteCheckIn(checkIn.id), 'Giriş silindi.')}>
                      Geri al
                    </ConfirmButton>
                  </>
                )}
              </Rows>
            )}
          </Resource>
        </section>
      </div>
    </>
  );
}
