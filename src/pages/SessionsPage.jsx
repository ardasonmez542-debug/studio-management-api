// Haftalık ders programı; derse tıklayınca katılımcılar ve düzenleme açılır.
import { useCallback, useState } from 'react';
import useResource from '../hooks/useResource.js';
import { addDays, dayMonth, gymDate, longDate, weekday, weekStart } from '../api.js';
import { ErrorMessage, PageHeading, Resource } from '../components/Feedback.jsx';
import { ConfirmButton, MemberPicker, notify, Seats } from '../components/Bits.jsx';
import Drawer from '../components/Drawer.jsx';
import EditForm from '../components/EditForm.jsx';
import Icon from '../components/Icon.jsx';
import { bookMember, cancelBooking, createSession, deleteSession, getAttendees, getSessions, updateSession } from '../services/session.service.js';
import { classTypes, rooms, trainers } from '../services/catalog.service.js';
import { getMembers } from '../services/member.service.js';

const loadOptions = async (options) => {
  const [roomList, trainerList, typeList] = await Promise.all([rooms.list(options), trainers.list(options), classTypes.list(options)]);
  return { rooms: roomList, trainers: trainerList, types: typeList };
};

function SessionForm({ session, date, options, onSaved }) {
  const initial = session || { date, time: '18:00', durationMinutes: 60, classTypeId: '', roomId: '', trainerId: '', capacity: 12 };
  return <EditForm label={session ? 'Dersi güncelle' : 'Dersi ekle'} initial={initial} fields={[
    { name: 'classTypeId', label: 'Ders', type: 'select', options: options.types, required: true },
    { name: 'date', label: 'Tarih', type: 'date', required: true },
    { name: 'time', label: 'Saat', type: 'time', required: true },
    { name: 'durationMinutes', label: 'Süre (dakika)', type: 'number', min: 15, max: 240, required: true },
    { name: 'trainerId', label: 'Eğitmen', type: 'select', options: options.trainers, required: true },
    { name: 'roomId', label: 'Salon', type: 'select', required: true, options: options.rooms.map((x) => ({ id: x.id, name: `${x.name} (${x.capacity} kişi)` })) },
    { name: 'capacity', label: 'Kontenjan', type: 'number', min: 1, max: 500, required: true },
  ]} onSave={async (values) => {
    const body = { date: values.date, time: values.time };
    for (const key of ['durationMinutes', 'classTypeId', 'roomId', 'trainerId', 'capacity']) body[key] = Number(values[key]);
    onSaved(session ? await updateSession(session.id, body) : await createSession(body));
  }} />;
}

function Attendees({ session, onChange }) {
  const list = useResource(useCallback((options) => getAttendees(session.id, options), [session.id]));
  const members = useResource(getMembers);
  const [error, setError] = useState(null);
  async function run(work) { setError(null); try { await work(); list.reload(); onChange(); return true; } catch (failure) { setError(failure); return false; } }
  return <Resource resource={{ ...list, data: list.data && { people: list.data } }}>{({ people }) => <>
    <h3>Katılımcılar <span className="muted">{people.length}/{session.capacity}</span></h3>
    {people.length === 0 && <p className="muted">Henüz rezervasyon yok.</p>}
    <ul className="rows">{people.map((x) => <li key={x.id}><a className="grow" href={`#members/${x.id}`}>{x.name}</a><button type="button" className="button quiet" onClick={() => run(() => cancelBooking(session.id, x.id))}>Çıkar<span className="visually-hidden"> {x.name}</span></button></li>)}</ul>
    {session.date < gymDate() ? <p className="muted">Geçmiş derse rezervasyon eklenemez.</p> : people.length >= session.capacity ? <p className="muted">Ders dolu.</p>
      : <Resource resource={members}>{(data) => <MemberPicker action="Ekle" limit={4} label="Derse eklenecek üyeyi ara" members={data.filter((x) => x.isActive && !people.some((p) => p.id === x.id))} onPick={(x) => run(() => bookMember(session.id, x.id))} />}</Resource>}
    <ErrorMessage error={error} />
  </>}</Resource>;
}

export default function SessionsPage() {
  const today = gymDate();
  const [monday, setMonday] = useState(weekStart(today));
  const [roomId, setRoomId] = useState('');
  const [open, setOpen] = useState(null);
  const [error, setError] = useState(null);
  const sessions = useResource(useCallback((options) => getSessions(monday, addDays(monday, 6), options), [monday]));
  const options = useResource(loadOptions);
  const days = Array.from({ length: 7 }, (_, i) => addDays(monday, i));
  const close = () => { setOpen(null); setError(null); };
  const saved = (session, text) => { close(); setMonday(weekStart(session.date)); notify(text); sessions.reload(); };
  // Rezervasyondan sonra açık paneldeki sayı da güncel listeden okunur.
  const selected = open?.id ? sessions.data?.find((x) => x.id === open.id) || open : null;

  return <>
    <PageHeading title="Ders Programı"><button type="button" className="button primary" disabled={!options.data} onClick={() => setOpen({ date: days.includes(today) ? today : monday })}><Icon name="plus" />Yeni ders</button></PageHeading>
    <div className="toolbar">
      <div className="week-nav"><button type="button" className="icon-button" aria-label="Önceki hafta" onClick={() => setMonday(addDays(monday, -7))}><Icon name="prev" /></button><strong>{dayMonth(monday)} - {dayMonth(days[6])}</strong><button type="button" className="icon-button" aria-label="Sonraki hafta" onClick={() => setMonday(addDays(monday, 7))}><Icon name="next" /></button>
        {monday !== weekStart(today) && <button type="button" className="button secondary" onClick={() => setMonday(weekStart(today))}>Bu hafta</button>}</div>
      <label className="inline-field">Salon <select value={roomId} onChange={(e) => setRoomId(e.target.value)}><option value="">Tümü</option>{options.data?.rooms.map((x) => <option key={x.id} value={x.id}>{x.name}</option>)}</select></label>
    </div>
    <ErrorMessage error={options.error} retry={options.reload} />
    <Resource resource={{ ...sessions, data: sessions.data && { list: sessions.data } }}>{({ list }) => <div className="week">{days.map((date) => {
      const items = list.filter((x) => x.date === date && (!roomId || x.roomId === Number(roomId)));
      return <section key={date} className={date === today ? 'day today' : 'day'}><h2>{weekday(date)}<small>{dayMonth(date)}{date === today && ', bugün'}</small></h2>
        {items.length === 0 && <p className="muted">Ders yok</p>}
        {items.map((x) => <button type="button" key={x.id} className="class-card" onClick={() => setOpen(x)}><span className="class-time">{x.time} - {x.endTime}</span><strong><span className={`dot c${x.classTypeId % 5}`} />{x.classType}</strong><small>{x.trainer}</small><small>{x.room}</small><Seats {...x} /></button>)}
      </section>;
    })}</div>}</Resource>

    {open && !open.id && options.data && <Drawer title="Yeni ders" onClose={close}><SessionForm date={open.date} options={options.data} onSaved={(x) => saved(x, 'Ders programa eklendi.')} /></Drawer>}
    {selected && options.data && <Drawer title={selected.classType} onClose={close}>
      <p className="muted">{longDate(selected.date)} {weekday(selected.date)}, {selected.time} - {selected.endTime}<br />{selected.trainer}, {selected.room}</p>
      <Attendees key={selected.id} session={selected} onChange={sessions.reload} />
      <details className="drawer-section"><summary>Dersi düzenle</summary><SessionForm session={selected} options={options.data} onSaved={(x) => saved(x, 'Ders güncellendi.')} /></details>
      <ErrorMessage error={error} />
      <ConfirmButton question="Ders ve rezervasyonları silinsin mi?" onConfirm={async () => { try { await deleteSession(selected.id); close(); notify('Ders silindi.'); sessions.reload(); } catch (failure) { setError(failure); } }}>Dersi sil</ConfirmButton>
    </Drawer>}
  </>;
}
