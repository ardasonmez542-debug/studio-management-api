// Haftalık ders programı; derse tıklayınca katılımcılar ve düzenleme açılır.
import { useCallback, useState } from 'react';
import useResource from '../hooks/useResource.js';
import { addDays, dayMonth, gymDate, longDate, weekday, weekStart } from '../format.js';
import { ErrorMessage, PageHeading, Resource } from '../components/Feedback.jsx';
import ClassName from '../components/ClassName.jsx';
import ConfirmButton from '../components/ConfirmButton.jsx';
import Drawer from '../components/Drawer.jsx';
import Icon from '../components/Icon.jsx';
import { notify } from '../components/Notice.jsx';
import Seats from '../components/Seats.jsx';
import Attendees from '../components/session/Attendees.jsx';
import SessionForm from '../components/session/SessionForm.jsx';
import { deleteSession, getSessions } from '../services/session.service.js';
import { classTypes, rooms, trainers } from '../services/catalog.service.js';

// Ders formundaki seçim kutuları için üç listeyi aynı anda getirir.
async function loadOptions(options) {
  const [roomList, trainerList, classTypeList] = await Promise.all([
    rooms.list(options),
    trainers.list(options),
    classTypes.list(options),
  ]);
  return { rooms: roomList, trainers: trainerList, classTypes: classTypeList };
}

function WeekPicker({ monday, onChange }) {
  const thisWeek = weekStart(gymDate());
  return (
    <div className="week-nav">
      <button type="button" className="icon-button" aria-label="Önceki hafta" onClick={() => onChange(addDays(monday, -7))}>
        <Icon name="prev" />
      </button>
      <strong>{dayMonth(monday)} - {dayMonth(addDays(monday, 6))}</strong>
      <button type="button" className="icon-button" aria-label="Sonraki hafta" onClick={() => onChange(addDays(monday, 7))}>
        <Icon name="next" />
      </button>
      {monday !== thisWeek && (
        <button type="button" className="button secondary" onClick={() => onChange(thisWeek)}>Bu hafta</button>
      )}
    </div>
  );
}

function Day({ date, sessions, onOpen }) {
  const isToday = date === gymDate();
  return (
    <section className={isToday ? 'day today' : 'day'}>
      <h2>{weekday(date)}<small>{dayMonth(date)}{isToday && ', bugün'}</small></h2>
      {sessions.length === 0 && <p className="muted">Ders yok</p>}
      {sessions.map((session) => (
        <button type="button" key={session.id} className="class-card" onClick={() => onOpen(session)}>
          <span className="class-time">{session.time} - {session.endTime}</span>
          <ClassName session={session} />
          <small>{session.trainer}</small>
          <small>{session.room}</small>
          <Seats booked={session.booked} capacity={session.capacity} />
        </button>
      ))}
    </section>
  );
}

export default function SessionsPage() {
  const today = gymDate();
  const [monday, setMonday] = useState(weekStart(today));
  const [roomId, setRoomId] = useState('');
  const [isAdding, setIsAdding] = useState(false);
  const [openSession, setOpenSession] = useState(null);
  const [error, setError] = useState(null);

  const sessions = useResource(useCallback((options) => getSessions(monday, addDays(monday, 6), options), [monday]));
  const options = useResource(loadOptions);

  const days = [0, 1, 2, 3, 4, 5, 6].map((number) => addDays(monday, number));
  // Rezervasyondan sonra açık paneldeki sayı da güncel listeden okunur.
  const selected = openSession && (sessions.data?.find((session) => session.id === openSession.id) || openSession);

  function close() {
    setIsAdding(false);
    setOpenSession(null);
    setError(null);
  }

  function finish(message) {
    close();
    notify(message);
    sessions.reload();
  }

  function finishSave(session, message) {
    setMonday(weekStart(session.date)); // ders başka haftaya alındıysa o hafta gösterilir
    finish(message);
  }

  async function deleteSelected() {
    try {
      await deleteSession(selected.id);
      finish('Ders silindi.');
    } catch (failure) {
      setError(failure);
    }
  }

  function sessionsOn(date, list) {
    return list.filter((session) => session.date === date && (roomId === '' || session.roomId === Number(roomId)));
  }

  return (
    <>
      <PageHeading title="Ders Programı">
        <button type="button" className="button primary" disabled={!options.data} onClick={() => setIsAdding(true)}>
          <Icon name="plus" />Yeni ders
        </button>
      </PageHeading>

      <div className="toolbar">
        <WeekPicker monday={monday} onChange={setMonday} />
        <label className="inline-field">
          Salon{' '}
          <select value={roomId} onChange={(event) => setRoomId(event.target.value)}>
            <option value="">Tümü</option>
            {options.data?.rooms.map((room) => <option key={room.id} value={room.id}>{room.name}</option>)}
          </select>
        </label>
      </div>
      <ErrorMessage error={options.error} retry={options.reload} />

      <Resource resource={sessions} allowEmpty>
        {(list) => (
          <div className="week">
            {days.map((date) => <Day key={date} date={date} sessions={sessionsOn(date, list)} onOpen={setOpenSession} />)}
          </div>
        )}
      </Resource>

      {isAdding && options.data && (
        <Drawer title="Yeni ders" onClose={close}>
          <SessionForm
            date={days.includes(today) ? today : monday}
            options={options.data}
            onSaved={(session) => finishSave(session, 'Ders programa eklendi.')}
          />
        </Drawer>
      )}

      {selected && options.data && (
        <Drawer title={selected.classType} onClose={close}>
          <p className="muted">
            {longDate(selected.date)} {weekday(selected.date)}, {selected.time} - {selected.endTime}
            <br />
            {selected.trainer}, {selected.room}
          </p>
          <Attendees session={selected} onChange={sessions.reload} />
          <details className="drawer-section">
            <summary>Dersi düzenle</summary>
            <SessionForm session={selected} options={options.data} onSaved={(session) => finishSave(session, 'Ders güncellendi.')} />
          </details>
          <ErrorMessage error={error} />
          <ConfirmButton question="Ders ve rezervasyonları silinsin mi?" onConfirm={deleteSelected}>Dersi sil</ConfirmButton>
        </Drawer>
      )}
    </>
  );
}
