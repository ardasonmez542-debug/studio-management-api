// Yönetim bölümündeki dört liste aynı düzeni kullanır; farkları aşağıdaki tanımdadır.
import { useState } from 'react';
import useResource from '../hooks/useResource.js';
import { money } from '../api.js';
import { ErrorMessage, PageHeading, Resource } from '../components/Feedback.jsx';
import { ConfirmButton, notify } from '../components/Bits.jsx';
import Drawer from '../components/Drawer.jsx';
import EditForm from '../components/EditForm.jsx';
import Icon from '../components/Icon.jsx';
import { classTypes, plans, rooms, setPlanActive, trainers } from '../services/catalog.service.js';

const nameField = (label, maxLength = 60) => ({ name: 'name', label, required: true, minLength: 2, maxLength, autoComplete: 'off' });
const kinds = {
  plans: { title: 'Paketler', one: 'paket', service: plans, blank: { name: '', months: 1, price: '' },
    fields: [nameField('Paket adı'), { name: 'months', label: 'Süre (ay)', type: 'number', min: 1, max: 36, required: true }, { name: 'price', label: 'Fiyat (TL)', type: 'number', min: 1, max: 1000000, step: '0.01', required: true, inputMode: 'decimal', help: 'Yeni fiyat yalnızca bundan sonraki satışlara uygulanır' }],
    body: (x) => ({ name: x.name, months: Number(x.months), price: Number(x.price) }),
    columns: [['Süre', (x) => `${x.months} ay`], ['Fiyat', (x) => money(x.price)], ['Satış', (x) => <span className={`status ${x.isActive ? 'active' : 'none'}`}>{x.isActive ? 'Açık' : 'Kapalı'}</span>]] },
  trainers: { title: 'Eğitmenler', one: 'eğitmen', service: trainers, blank: { name: '', specialty: '', phone: '' },
    fields: [nameField('Ad soyad', 100), { name: 'specialty', label: 'Uzmanlık', maxLength: 100 }, { name: 'phone', label: 'Telefon', type: 'tel', maxLength: 20, placeholder: '0555 000 00 00' }],
    body: (x) => ({ name: x.name, specialty: x.specialty, phone: x.phone.trim() || null }), columns: [['Uzmanlık', (x) => x.specialty || '-'], ['Telefon', (x) => x.phone || '-']] },
  rooms: { title: 'Salonlar', one: 'salon', service: rooms, blank: { name: '', capacity: 12 },
    fields: [nameField('Salon adı'), { name: 'capacity', label: 'Kapasite', type: 'number', min: 1, max: 500, required: true }],
    body: (x) => ({ name: x.name, capacity: Number(x.capacity) }), columns: [['Kapasite', (x) => `${x.capacity} kişi`]] },
  'class-types': { title: 'Ders Türleri', one: 'ders türü', service: classTypes, blank: { name: '' }, fields: [nameField('Ders adı')], body: (x) => ({ name: x.name }), columns: [] },
};

export default function CatalogPage({ kind }) {
  const { title, one, service, blank, fields, body, columns } = kinds[kind];
  const items = useResource(service.list);
  const [open, setOpen] = useState(null);
  const [error, setError] = useState(null);
  const done = (text) => { setOpen(null); setError(null); notify(text); items.reload(); };
  async function run(work, text) { try { await work(); done(text); } catch (failure) { setError(failure); } }
  return <>
    <PageHeading title={title}><button type="button" className="button primary" onClick={() => setOpen(blank)}><Icon name="plus" />Yeni {one}</button></PageHeading>
    <ErrorMessage error={error} />
    <Resource resource={items} empty={`İlk kaydı Yeni ${one} düğmesiyle ekleyin.`}>{(data) => <div className="table-panel"><table className="stack-table"><thead><tr><th>Ad</th>{columns.map(([label]) => <th key={label}>{label}</th>)}<th><span className="visually-hidden">İşlem</span></th></tr></thead>
      <tbody>{data.map((x) => <tr key={x.id}><td><strong>{x.name}</strong></td>{columns.map(([label, show]) => <td key={label} data-label={label}>{show(x)}</td>)}<td className="actions"><button type="button" className="button secondary" onClick={() => setOpen(x)}>Düzenle<span className="visually-hidden"> {x.name}</span></button>
        {kind === 'plans' ? <button type="button" className="button quiet" onClick={() => run(() => setPlanActive(x.id, !x.isActive), x.isActive ? 'Paket satışa kapatıldı.' : 'Paket satışa açıldı.')}>{x.isActive ? 'Satışa kapat' : 'Satışa aç'}</button>
          : <ConfirmButton className="button quiet" question="Silinsin mi?" onConfirm={() => run(() => service.remove(x.id), `${x.name} silindi.`)}>Sil</ConfirmButton>}</td></tr>)}</tbody></table></div>}</Resource>
    {open && <Drawer title={open.id ? `${open.name}` : `Yeni ${one}`} onClose={() => setOpen(null)}><EditForm initial={open} fields={fields} onSave={async (values) => { await (open.id ? service.update(open.id, body(values)) : service.create(body(values))); done('Kaydedildi.'); }} /></Drawer>}
  </>;
}
