// Tek üyenin sayfası: üyelikler, ödemeler, girişler ve rezervasyonlar.
import { useCallback, useState } from 'react';
import useResource from '../hooks/useResource.js';
import { clock, dayMonth, localDate, longDate, money, shortDate, weekday } from '../format.js';
import { ErrorMessage, Resource } from '../components/Feedback.jsx';
import ConfirmButton from '../components/ConfirmButton.jsx';
import Drawer from '../components/Drawer.jsx';
import EditForm from '../components/EditForm.jsx';
import Icon from '../components/Icon.jsx';
import { notify } from '../components/Notice.jsx';
import Rows from '../components/Rows.jsx';
import Status from '../components/Status.jsx';
import MembershipTable from '../components/member/MembershipTable.jsx';
import PaymentForm from '../components/member/PaymentForm.jsx';
import SellForm from '../components/member/SellForm.jsx';
import { memberBody, memberFields, memberStatus } from '../components/member/memberHelpers.js';
import { cancelMembership, createCheckIn, getMemberById, setMemberActive, updateMember } from '../services/member.service.js';
import { plans as planService } from '../services/catalog.service.js';

function Summary({ member }) {
  const membership = member.membership;
  return (
    <dl className="stats three">
      <div>
        <dt>Durum</dt>
        <dd><Status value={memberStatus(member)} /></dd>
      </div>
      <div>
        <dt>{membership?.status === 'expired' ? 'Son paket' : 'Paket'}</dt>
        <dd>
          {membership?.plan || 'Yok'}
          {membership?.status === 'active' && <small>{membership.daysLeft} gün kaldı</small>}
        </dd>
      </div>
      <div>
        <dt>Borç</dt>
        <dd>{money(member.balance)}</dd>
      </div>
    </dl>
  );
}

function Payments({ payments }) {
  return (
    <section className="panel">
      <h2>Ödemeler</h2>
      <Rows items={payments} empty="Ödeme kaydı yok.">
        {(payment) => (
          <>
            <span className="grow">
              <strong>{money(payment.amount)}</strong>
              <small>{payment.plan}, {payment.method}</small>
            </span>
            <span className="muted">{shortDate(payment.paidOn)}</span>
          </>
        )}
      </Rows>
    </section>
  );
}

function Bookings({ bookings }) {
  return (
    <section className="panel">
      <h2>Yaklaşan rezervasyonlar</h2>
      <Rows items={bookings} empty="Rezervasyon yok.">
        {(session) => (
          <>
            <span className="grow">
              <strong>{session.classType}</strong>
              <small>{session.trainer}, {session.room}</small>
            </span>
            <span className="muted">{dayMonth(session.date)} {session.time}</span>
          </>
        )}
      </Rows>
    </section>
  );
}

function RecentCheckIns({ checkIns }) {
  return (
    <section className="panel">
      <h2>Son girişler</h2>
      <Rows items={checkIns.slice(0, 8)} empty="Son 90 günde giriş yok.">
        {(checkIn) => {
          const day = localDate(checkIn.at);
          return (
            <>
              <span className="grow">{dayMonth(day)} {weekday(day)}</span>
              <time>{clock(checkIn.at)}</time>
            </>
          );
        }}
      </Rows>
    </section>
  );
}

export default function MemberPage({ id }) {
  const detail = useResource(useCallback((options) => getMemberById(id, options), [id]));
  const plans = useResource(planService.list);
  const [drawer, setDrawer] = useState(null); // açık panel: 'edit', 'sell', 'pay' veya null
  const [membershipToPay, setMembershipToPay] = useState(null);
  const [error, setError] = useState(null);

  // Başarılı işlemden sonra paneli kapatır, bilgi verir ve üyeyi yeniden yükler.
  function finish(message) {
    setDrawer(null);
    setError(null);
    notify(message);
    detail.reload();
  }

  async function run(work, message) {
    try {
      await work();
      finish(message);
    } catch (failure) {
      setError(failure);
    }
  }

  async function saveMember(values) {
    await updateMember(id, memberBody(values));
    finish('Üye bilgileri güncellendi.');
  }

  function openPayment(membership) {
    setMembershipToPay(membership);
    setDrawer('pay');
  }

  function showMember({ member, memberships, payments, checkIns, bookings }) {
    const contact = [member.phone, member.email, `${longDate(member.joinedOn)} tarihinden beri üye`];
    return (
      <>
        <div className="page-heading">
          <div>
            <h1>{member.name}</h1>
            <p className="muted">{contact.filter(Boolean).join(' · ')}</p>
          </div>
          <div className="heading-actions">
            <button type="button" className="button secondary" onClick={() => setDrawer('edit')}>Düzenle</button>
            {member.isActive && member.status === 'active' && (
              <button type="button" className="button secondary" onClick={() => run(() => createCheckIn(id), 'Giriş kaydedildi.')}>
                <Icon name="door" />Giriş kaydet
              </button>
            )}
            {member.isActive && (
              <button type="button" className="button primary" onClick={() => setDrawer('sell')}>
                <Icon name="plans" />Paket sat
              </button>
            )}
          </div>
        </div>

        <ErrorMessage error={error} />
        <Summary member={member} />
        {member.notes && <p className="note"><strong>Not:</strong> {member.notes}</p>}

        <section className="panel">
          <h2>Üyelikler</h2>
          <MembershipTable
            memberships={memberships}
            onPay={openPayment}
            onCancel={(membership) => run(() => cancelMembership(membership.id), 'Üyelik iptal edildi.')}
          />
        </section>
        <div className="split">
          <Payments payments={payments} />
          <div>
            <Bookings bookings={bookings} />
            <RecentCheckIns checkIns={checkIns} />
          </div>
        </div>

        <div className="page-end">
          {member.isActive ? (
            <ConfirmButton question="Üye arşive taşınsın mı? Kayıtları silinmez." onConfirm={() => run(() => setMemberActive(id, false), 'Üye arşive taşındı.')}>
              Üyeyi arşivle
            </ConfirmButton>
          ) : (
            <button type="button" className="button secondary" onClick={() => run(() => setMemberActive(id, true), 'Üye arşivden çıkarıldı.')}>
              Arşivden çıkar
            </button>
          )}
        </div>

        {drawer === 'edit' && (
          <Drawer title="Üyeyi düzenle" onClose={() => setDrawer(null)}>
            <EditForm initial={member} fields={memberFields} onSave={saveMember} />
          </Drawer>
        )}
        {drawer === 'sell' && (
          <Drawer title="Paket sat" onClose={() => setDrawer(null)}>
            <Resource resource={plans}>
              {(allPlans) => <SellForm memberId={id} memberships={memberships} plans={allPlans} onSaved={() => finish('Paket satıldı.')} />}
            </Resource>
          </Drawer>
        )}
        {drawer === 'pay' && (
          <Drawer title="Ödeme al" onClose={() => setDrawer(null)}>
            <PaymentForm membership={membershipToPay} onSaved={() => finish('Ödeme kaydedildi.')} />
          </Drawer>
        )}
      </>
    );
  }

  return (
    <>
      <a className="back" href="#members"><Icon name="back" />Üyeler</a>
      <Resource resource={detail}>{showMember}</Resource>
    </>
  );
}
