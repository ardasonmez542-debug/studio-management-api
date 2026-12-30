// Seçilen ayın tahsilatları ve borcu olan üyeler.
import { useCallback, useState } from 'react';
import useResource from '../hooks/useResource.js';
import { lastMonths, money, monthLabel, shortDate } from '../format.js';
import { PageHeading, Resource } from '../components/Feedback.jsx';
import Rows from '../components/Rows.jsx';
import { getPayments } from '../services/member.service.js';

function PaymentTable({ payments }) {
  return (
    <table className="stack-table">
      <thead>
        <tr><th>Üye</th><th>Paket</th><th>Yöntem</th><th>Tarih</th><th className="num">Tutar</th></tr>
      </thead>
      <tbody>
        {payments.map((payment) => (
          <tr key={payment.id}>
            <td><a className="row-link" href={`#members/${payment.memberId}`}><strong>{payment.member}</strong></a></td>
            <td data-label="Paket">{payment.plan}</td>
            <td data-label="Yöntem">{payment.method}</td>
            <td data-label="Tarih">{shortDate(payment.paidOn)}</td>
            <td data-label="Tutar" className="num">{money(payment.amount)}</td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}

export default function PaymentsPage() {
  const months = lastMonths(12);
  const [month, setMonth] = useState(months[0]);
  // Ay değişince yükleme fonksiyonu da değişir ve useResource yeni ayı getirir.
  const payments = useResource(useCallback((options) => getPayments(month, options), [month]));

  return (
    <>
      <PageHeading title="Ödemeler">
        <label className="inline-field">
          Ay{' '}
          <select value={month} onChange={(event) => setMonth(event.target.value)}>
            {months.map((item) => <option key={item} value={item}>{monthLabel(item)}</option>)}
          </select>
        </label>
      </PageHeading>

      <Resource resource={payments}>
        {(data) => (
          <div className="split wide-left">
            <section className="panel">
              <div className="panel-heading">
                <h2>Tahsilatlar</h2>
                <strong>{money(data.total)}</strong>
              </div>
              {data.payments.length === 0
                ? <p className="muted">{monthLabel(month)} için ödeme kaydı yok.</p>
                : <PaymentTable payments={data.payments} />}
            </section>
            <section className="panel">
              <h2>Bekleyen ödemeler</h2>
              <Rows items={data.debtors} empty="Borcu olan üye yok.">
                {(member) => (
                  <>
                    <a className="grow" href={`#members/${member.id}`}>
                      <strong>{member.name}</strong>
                      <small>{member.phone}</small>
                    </a>
                    <strong>{money(member.balance)}</strong>
                  </>
                )}
              </Rows>
            </section>
          </div>
        )}
      </Resource>
    </>
  );
}
