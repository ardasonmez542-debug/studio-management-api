import { useCallback, useState } from 'react';
import useResource from '../hooks/useResource.js';
import { gymDate, money, monthLabel, shortDate } from '../api.js';
import { PageHeading, Resource } from '../components/Feedback.jsx';
import { getPayments } from '../services/member.service.js';

export default function PaymentsPage() {
  const [month, setMonth] = useState(gymDate().slice(0, 7));
  const payments = useResource(useCallback((options) => getPayments(month, options), [month]));
  const months = Array.from({ length: 12 }, (_, i) => { const date = new Date(`${gymDate().slice(0, 7)}-01T12:00:00Z`); date.setUTCMonth(date.getUTCMonth() - i); return date.toISOString().slice(0, 7); });
  return <>
    <PageHeading title="Ödemeler"><label className="inline-field">Ay <select value={month} onChange={(e) => setMonth(e.target.value)}>{months.map((x) => <option key={x} value={x}>{monthLabel(x)}</option>)}</select></label></PageHeading>
    <Resource resource={payments}>{(data) => <div className="split wide-left">
      <section className="panel"><div className="panel-heading"><h2>Tahsilatlar</h2><strong>{money(data.total)}</strong></div>
        {data.payments.length === 0 ? <p className="muted">{monthLabel(month)} için ödeme kaydı yok.</p> : <table className="stack-table"><thead><tr><th>Üye</th><th>Paket</th><th>Yöntem</th><th>Tarih</th><th className="num">Tutar</th></tr></thead><tbody>{data.payments.map((x) => <tr key={x.id}><td><a className="row-link" href={`#members/${x.memberId}`}><strong>{x.member}</strong></a></td><td data-label="Paket">{x.plan}</td><td data-label="Yöntem">{x.method}</td><td data-label="Tarih">{shortDate(x.paidOn)}</td><td data-label="Tutar" className="num">{money(x.amount)}</td></tr>)}</tbody></table>}</section>
      <section className="panel"><h2>Bekleyen ödemeler</h2>{data.debtors.length === 0 ? <p className="muted">Borcu olan üye yok.</p> : <ul className="rows">{data.debtors.map((x) => <li key={x.id}><a className="grow" href={`#members/${x.id}`}><strong>{x.name}</strong><small>{x.phone}</small></a><strong>{money(x.balance)}</strong></li>)}</ul>}</section>
    </div>}</Resource>
  </>;
}
