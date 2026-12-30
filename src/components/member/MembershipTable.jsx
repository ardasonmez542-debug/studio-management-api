// Üyenin aldığı paketler; borç varsa ödeme alma, süren üyelikte iptal düğmesi çıkar.
import ConfirmButton from '../ConfirmButton.jsx';
import Status from '../Status.jsx';
import { money, shortDate } from '../../format.js';

export default function MembershipTable({ memberships, onPay, onCancel }) {
  if (memberships.length === 0) return <p className="muted">Henüz paket satılmadı.</p>;
  return (
    <table className="stack-table">
      <thead>
        <tr>
          <th>Paket</th>
          <th>Tarih</th>
          <th>Durum</th>
          <th className="num">Fiyat</th>
          <th className="num">Kalan</th>
          <th><span className="visually-hidden">İşlem</span></th>
        </tr>
      </thead>
      <tbody>
        {memberships.map((membership) => {
          const hasDebt = membership.balance > 0;
          const canCancel = membership.status === 'active' || membership.status === 'upcoming';
          return (
            <tr key={membership.id}>
              <td><strong>{membership.plan}</strong></td>
              <td data-label="Tarih">{shortDate(membership.startsOn)} - {shortDate(membership.endsOn)}</td>
              <td data-label="Durum"><Status value={membership.status} /></td>
              <td data-label="Fiyat" className="num">{money(membership.price)}</td>
              <td data-label="Kalan" className="num">{hasDebt ? <strong>{money(membership.balance)}</strong> : '-'}</td>
              <td className="actions">
                {hasDebt && <button type="button" className="button secondary" onClick={() => onPay(membership)}>Ödeme al</button>}
                {canCancel && (
                  <ConfirmButton className="button quiet" question="Üyelik iptal edilsin mi?" onConfirm={() => onCancel(membership)}>
                    İptal et
                  </ConfirmButton>
                )}
              </td>
            </tr>
          );
        })}
      </tbody>
    </table>
  );
}
