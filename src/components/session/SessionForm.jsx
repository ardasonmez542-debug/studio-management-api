// Ders ekleme ve düzenleme formu. session verilirse günceller, verilmezse yeni ders ekler.
import EditForm from '../EditForm.jsx';
import { createSession, updateSession } from '../../services/session.service.js';

export default function SessionForm({ session, date, options, onSaved }) {
  const newSession = { date, time: '18:00', durationMinutes: 60, classTypeId: '', roomId: '', trainerId: '', capacity: 12 };
  const roomOptions = options.rooms.map((room) => ({ id: room.id, name: `${room.name} (${room.capacity} kişi)` }));

  const fields = [
    { name: 'classTypeId', label: 'Ders', type: 'select', options: options.classTypes, required: true },
    { name: 'date', label: 'Tarih', type: 'date', required: true },
    { name: 'time', label: 'Saat', type: 'time', required: true },
    { name: 'durationMinutes', label: 'Süre (dakika)', type: 'number', min: 15, max: 240, required: true },
    { name: 'trainerId', label: 'Eğitmen', type: 'select', options: options.trainers, required: true },
    { name: 'roomId', label: 'Salon', type: 'select', options: roomOptions, required: true },
    { name: 'capacity', label: 'Kontenjan', type: 'number', min: 1, max: 500, required: true },
  ];

  async function save(values) {
    // Form alanları metin döndürür; API sayı bekler.
    const body = {
      date: values.date,
      time: values.time,
      durationMinutes: Number(values.durationMinutes),
      classTypeId: Number(values.classTypeId),
      roomId: Number(values.roomId),
      trainerId: Number(values.trainerId),
      capacity: Number(values.capacity),
    };
    const saved = session ? await updateSession(session.id, body) : await createSession(body);
    onSaved(saved);
  }

  return <EditForm label={session ? 'Dersi güncelle' : 'Dersi ekle'} initial={session || newSession} fields={fields} onSave={save} />;
}
