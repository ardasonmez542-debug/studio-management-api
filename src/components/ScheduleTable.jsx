// Oturum listesini satırlara dönüştürür; kendi başına API isteği göndermez.
import { dateLabel } from '../api.js';
import LessonTag from './LessonTag.jsx';

export default function ScheduleTable({ sessions, showDate = false, onEdit }) {
  return <ul className="session-list">{sessions.map((session) => <li key={session.id}>
    <strong className="session-time">{session.time}</strong>
    <div className="session-main">
      <LessonTag name={session.lesson} />
      <span>{session.room}, {session.trainer}</span>
      {showDate && <span className="muted">{dateLabel(session.date)}</span>}
    </div>
    {onEdit && <button className="button secondary" aria-label={`${session.lesson}, ${session.time} oturumunu düzenle`} onClick={() => onEdit(session)}>Düzenle</button>}
  </li>)}</ul>;
}
