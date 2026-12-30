// Üyeliğin kalan borcuna ödeme alma formu.
import EditForm from '../EditForm.jsx';
import { money } from '../../format.js';
import { addPayment } from '../../services/member.service.js';

export const methodField = {
  name: 'method',
  label: 'Ödeme yöntemi',
  type: 'select',
  required: true,
  options: [
    { id: 'Nakit', name: 'Nakit' },
    { id: 'Kart', name: 'Kart' },
    { id: 'Havale', name: 'Havale' },
  ],
};

export default function PaymentForm({ membership, onSaved }) {
  const amountField = {
    name: 'amount',
    label: 'Tutar (TL)',
    type: 'number',
    min: '0.01',
    max: membership.balance,
    step: '0.01',
    required: true,
    inputMode: 'decimal',
  };

  async function save(values) {
    await addPayment(membership.id, { amount: Number(values.amount), method: values.method });
    onSaved();
  }

  return (
    <>
      <p className="muted">{membership.plan} paketinden kalan borç {money(membership.balance)}</p>
      <EditForm label="Ödemeyi kaydet" initial={{ amount: membership.balance, method: 'Kart' }} fields={[amountField, methodField]} onSave={save} />
    </>
  );
}
