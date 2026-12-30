// Yönetim bölümündeki dört listenin tanımı. CatalogPage hepsini aynı düzenle gösterir.
// blank: yeni kaydın ilk değerleri, fields: form alanları, columns: tablo sütunları,
// toBody: form değerlerini API'nin beklediği biçime çevirir.
import { money } from '../format.js';
import { classTypes, plans, rooms, trainers } from '../services/catalog.service.js';

const nameField = { name: 'name', label: 'Ad', required: true, minLength: 2, maxLength: 60, autoComplete: 'off' };

export const catalogs = {
  plans: {
    title: 'Paketler',
    singular: 'paket',
    service: plans,
    blank: { name: '', months: 1, price: '' },
    fields: [
      { ...nameField, label: 'Paket adı' },
      { name: 'months', label: 'Süre (ay)', type: 'number', min: 1, max: 36, required: true },
      {
        name: 'price',
        label: 'Fiyat (TL)',
        type: 'number',
        min: 1,
        max: 1000000,
        step: '0.01',
        required: true,
        inputMode: 'decimal',
        help: 'Yeni fiyat yalnızca bundan sonraki satışlara uygulanır',
      },
    ],
    columns: [
      { label: 'Süre', show: (plan) => `${plan.months} ay` },
      { label: 'Fiyat', show: (plan) => money(plan.price) },
      {
        label: 'Satış',
        show: (plan) => (plan.isActive ? <span className="status active">Açık</span> : <span className="status none">Kapalı</span>),
      },
    ],
    toBody: (values) => ({ name: values.name, months: Number(values.months), price: Number(values.price) }),
  },

  trainers: {
    title: 'Eğitmenler',
    singular: 'eğitmen',
    service: trainers,
    blank: { name: '', specialty: '', phone: '' },
    fields: [
      { ...nameField, label: 'Ad soyad', maxLength: 100 },
      { name: 'specialty', label: 'Uzmanlık', maxLength: 100 },
      { name: 'phone', label: 'Telefon', type: 'tel', maxLength: 20, placeholder: '0555 000 00 00' },
    ],
    columns: [
      { label: 'Uzmanlık', show: (trainer) => trainer.specialty || '-' },
      { label: 'Telefon', show: (trainer) => trainer.phone || '-' },
    ],
    toBody: (values) => ({ name: values.name, specialty: values.specialty, phone: values.phone.trim() || null }),
  },

  rooms: {
    title: 'Salonlar',
    singular: 'salon',
    service: rooms,
    blank: { name: '', capacity: 12 },
    fields: [
      { ...nameField, label: 'Salon adı' },
      { name: 'capacity', label: 'Kapasite', type: 'number', min: 1, max: 500, required: true },
    ],
    columns: [{ label: 'Kapasite', show: (room) => `${room.capacity} kişi` }],
    toBody: (values) => ({ name: values.name, capacity: Number(values.capacity) }),
  },

  'class-types': {
    title: 'Ders Türleri',
    singular: 'ders türü',
    service: classTypes,
    blank: { name: '' },
    fields: [{ ...nameField, label: 'Ders adı' }],
    columns: [],
    toBody: (values) => ({ name: values.name }),
  },
};
