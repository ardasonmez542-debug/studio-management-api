// Paket satma formu.
import EditForm from '../EditForm.jsx';
import { methodField } from './PaymentForm.jsx';
import { addDays, gymDate, money } from '../../format.js';
import { sellMembership } from '../../services/member.service.js';

// Süren üyelik varsa yeni paket, bittiği günün ertesinde başlar; yoksa bugün.
function firstFreeDay(memberships) {
  const endDates = memberships
    .filter((membership) => membership.status !== 'cancelled')
    .map((membership) => membership.endsOn)
    .sort();
  const lastEnd = endDates.at(-1);
  return lastEnd && lastEnd >= gymDate() ? addDays(lastEnd, 1) : gymDate();
}

function describePayment(plan, paidNow) {
  if (!plan) return 'Ödeme alınmadıysa 0 yazın';
  const remaining = plan.price - Number(paidNow || 0);
  if (remaining < 0) return 'Tutar paket fiyatını aşıyor';
  if (remaining > 0) return `${money(remaining)} borç olarak kalır`;
  return 'Ödemenin tamamı alınıyor';
}

export default function SellForm({ memberId, memberships, plans, onSaved }) {
  const plansForSale = plans.filter((plan) => plan.isActive);
  const startsOn = firstFreeDay(memberships);

  const fields = [
    {
      name: 'planId',
      label: 'Paket',
      type: 'select',
      required: true,
      options: plansForSale.map((plan) => ({ id: plan.id, name: `${plan.name} - ${money(plan.price)}` })),
    },
    {
      name: 'startsOn',
      label: 'Başlangıç',
      type: 'date',
      required: true,
      help: startsOn > gymDate() ? 'Mevcut üyeliğin bittiği günün ertesi' : undefined,
    },
    {
      name: 'paidNow',
      label: 'Şimdi alınan tutar (TL)',
      type: 'number',
      min: 0,
      step: '0.01',
      required: true,
      inputMode: 'decimal',
      help: (values) => describePayment(plansForSale.find((plan) => plan.id === Number(values.planId)), values.paidNow),
    },
    methodField,
  ];

  async function save(values) {
    await sellMembership(memberId, {
      planId: Number(values.planId),
      startsOn: values.startsOn,
      paidNow: Number(values.paidNow),
      method: values.method,
    });
    onSaved();
  }

  return <EditForm label="Satışı kaydet" initial={{ planId: '', startsOn, paidNow: '', method: 'Kart' }} fields={fields} onSave={save} />;
}
