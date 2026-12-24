// Tek üyenin üyelikleri, ödemeleri, girişleri ve rezervasyonları.
import { useCallback, useState } from 'react';
import useResource from '../hooks/useResource.js';
import { addDays, clock, gymDate, longDate, money, shortDate, dayMonth, weekday } from '../api.js';
import { ErrorMessage, Resource } from '../components/Feedback.jsx';
import { ConfirmButton, memberStatus, notify, Status } from '../components/Bits.jsx';
import Drawer from '../components/Drawer.jsx';
import EditForm from '../components/EditForm.jsx';
import Icon from '../components/Icon.jsx';
import { memberBody, memberFields } from '../components/memberFields.js';
import { addPayment, cancelMembership, createCheckIn, getMemberById, sellMembership, setMemberActive, updateMember } from '../services/member.service.js';
import { plans as planService } from '../services/catalog.service.js';

const methods = ['Nakit', 'Kart', 'Havale'].map((x) => ({ id: x, name: x }));
const methodField = { name: 'method', label: 'Ödeme yöntemi', type: 'select', options: methods, required: true };

export default function MemberPage({ id }) {
  const detail = useResource(useCallback((options) => getMemberById(id, options), [id]));
  const plans = useResource(planService.list);
  const [open, setOpen] = useState(null);
  const [error, setError] = useState(null);
  const done = (text) => { setOpen(null); setError(null); notify(text); detail.reload(); };
  async function run(work, text) { try { await work(); done(text); } catch (failure) { setError(failure); } }

  return <><a className="back" href="#members"><Icon name="back" />Üyeler</a>
    <Resource resource={detail}>{({ member, memberships, payments, checkIns, bookings }) => {
      const last = memberships.filter((x) => x.status !== 'cancelled').map((x) => x.endsOn).sort().at(-1);
      // Süren üyelik varsa yeni paket, bittiği günün ertesinde başlar.
      const startsOn = last && last >= gymDate() ? addDays(last, 1) : gymDate();
      const forSale = (plans.data || []).filter((x) => x.isActive);
      const current = member.membership;
      return <>
        <div className="page-heading"><div><h1>{member.name}</h1><p className="muted">{[member.phone, member.email, `${longDate(member.joinedOn)} tarihinden beri üye`].filter(Boolean).join(' · ')}</p></div>
          <div className="heading-actions"><button type="button" className="button secondary" onClick={() => setOpen('edit')}>Düzenle</button>
            {member.isActive && member.status === 'active' && <button type="button" className="button secondary" onClick={() => run(() => createCheckIn(id), 'Giriş kaydedildi.')}><Icon name="door" />Giriş kaydet</button>}
            {member.isActive && <button type="button" className="button primary" onClick={() => setOpen('sell')}><Icon name="plans" />Paket sat</button>}</div></div>
        <ErrorMessage error={error} />
        <dl className="stats three">
          <div><dt>Durum</dt><dd><Status value={memberStatus(member)} /></dd></div>
          <div><dt>{current?.status === 'expired' ? 'Son paket' : 'Paket'}</dt><dd>{current?.plan || 'Yok'}{current?.status === 'active' && <small>{current.daysLeft} gün kaldı</small>}</dd></div>
          <div><dt>Borç</dt><dd>{money(member.balance)}</dd></div>
        </dl>
        {member.notes && <p className="note"><strong>Not:</strong> {member.notes}</p>}
        <section className="panel"><h2>Üyelikler</h2>{memberships.length === 0 ? <p className="muted">Henüz paket satılmadı.</p> : <table className="stack-table"><thead><tr><th>Paket</th><th>Tarih</th><th>Durum</th><th className="num">Fiyat</th><th className="num">Kalan</th><th><span className="visually-hidden">İşlem</span></th></tr></thead><tbody>{memberships.map((x) => <tr key={x.id}>
          <td><strong>{x.plan}</strong></td><td data-label="Tarih">{shortDate(x.startsOn)} - {shortDate(x.endsOn)}</td><td data-label="Durum"><Status value={x.status} /></td><td data-label="Fiyat" className="num">{money(x.price)}</td><td data-label="Kalan" className="num">{x.balance > 0 ? <strong>{money(x.balance)}</strong> : '-'}</td>
          <td className="actions">{x.balance > 0 && <button type="button" className="button secondary" onClick={() => setOpen(x)}>Ödeme al</button>}{['active', 'upcoming'].includes(x.status) && <ConfirmButton className="button quiet" question="Üyelik iptal edilsin mi?" onConfirm={() => run(() => cancelMembership(x.id), 'Üyelik iptal edildi.')}>İptal et</ConfirmButton>}</td></tr>)}</tbody></table>}</section>
        <div className="split">
          <section className="panel"><h2>Ödemeler</h2>{payments.length === 0 ? <p className="muted">Ödeme kaydı yok.</p> : <ul className="rows">{payments.map((x) => <li key={x.id}><span className="grow"><strong>{money(x.amount)}</strong><small>{x.plan}, {x.method}</small></span><span className="muted">{shortDate(x.paidOn)}</span></li>)}</ul>}</section>
          <div>
            <section className="panel"><h2>Yaklaşan rezervasyonlar</h2>{bookings.length === 0 ? <p className="muted">Rezervasyon yok.</p> : <ul className="rows">{bookings.map((x) => <li key={x.id}><span className="grow"><strong>{x.classType}</strong><small>{x.trainer}, {x.room}</small></span><span className="muted">{dayMonth(x.date)} {x.time}</span></li>)}</ul>}</section>
            <section className="panel"><h2>Son girişler</h2>{checkIns.length === 0 ? <p className="muted">Son 90 günde giriş yok.</p> : <ul className="rows">{checkIns.slice(0, 8).map((x) => { const day = new Intl.DateTimeFormat('en-CA', { timeZone: 'Europe/Istanbul' }).format(new Date(x.at)); return <li key={x.id}><span className="grow">{dayMonth(day)} {weekday(day)}</span><time>{clock(x.at)}</time></li>; })}</ul>}</section>
          </div>
        </div>
        <div className="page-end">{member.isActive ? <ConfirmButton question="Üye arşive taşınsın mı? Kayıtları silinmez." onConfirm={() => run(() => setMemberActive(id, false), 'Üye arşive taşındı.')}>Üyeyi arşivle</ConfirmButton>
          : <button type="button" className="button secondary" onClick={() => run(() => setMemberActive(id, true), 'Üye arşivden çıkarıldı.')}>Arşivden çıkar</button>}</div>

        {open === 'edit' && <Drawer title="Üyeyi düzenle" onClose={() => setOpen(null)}><EditForm initial={member} fields={memberFields} onSave={async (values) => { await updateMember(id, memberBody(values)); done('Üye bilgileri güncellendi.'); }} /></Drawer>}
        {open === 'sell' && <Drawer title="Paket sat" onClose={() => setOpen(null)}><Resource resource={plans}>{() => <EditForm label="Satışı kaydet" initial={{ planId: '', startsOn, paidNow: '', method: 'Kart' }} fields={[
          { name: 'planId', label: 'Paket', type: 'select', required: true, options: forSale.map((x) => ({ id: x.id, name: `${x.name} - ${money(x.price)}` })) },
          { name: 'startsOn', label: 'Başlangıç', type: 'date', required: true, help: startsOn > gymDate() ? 'Mevcut üyeliğin bittiği günün ertesi' : undefined },
          { name: 'paidNow', label: 'Şimdi alınan tutar (TL)', type: 'number', min: 0, step: '0.01', required: true, inputMode: 'decimal', help: ({ planId, paidNow }) => { const plan = forSale.find((x) => x.id === Number(planId)); const rest = plan ? plan.price - Number(paidNow || 0) : 0; return !plan ? 'Ödeme alınmadıysa 0 yazın' : rest < 0 ? 'Tutar paket fiyatını aşıyor' : rest > 0 ? `${money(rest)} borç olarak kalır` : 'Ödemenin tamamı alınıyor'; } },
          methodField]} onSave={async (values) => { await sellMembership(id, { ...values, planId: Number(values.planId), paidNow: Number(values.paidNow) }); done('Paket satıldı.'); }} />}</Resource></Drawer>}
        {open?.id && <Drawer title="Ödeme al" onClose={() => setOpen(null)}><p className="muted">{open.plan} paketinden kalan borç {money(open.balance)}</p><EditForm label="Ödemeyi kaydet" initial={{ amount: open.balance, method: 'Kart' }} fields={[
          { name: 'amount', label: 'Tutar (TL)', type: 'number', min: '0.01', max: open.balance, step: '0.01', required: true, inputMode: 'decimal' }, methodField]}
          onSave={async (values) => { await addPayment(open.id, { ...values, amount: Number(values.amount) }); done('Ödeme kaydedildi.'); }} /></Drawer>}
      </>;
    }}</Resource></>;
}
