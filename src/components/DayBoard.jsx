// Günün derslerini salon satırlarına ve başlangıç saatlerine yerleştirir.
import { lessonTone } from './LessonTag.jsx';

const hourOf = (session) => Number(session.time.slice(0, 2));

export default function DayBoard({ sessions, rooms, nextId }) {
  // Pano en az 09-20 arasını gösterir; daha erken veya geç ders varsa genişler.
  const first = Math.min(9, ...sessions.map(hourOf));
  const last = Math.max(20, ...sessions.map(hourOf));
  const hours = Array.from({ length: last - first + 1 }, (_, index) => first + index);
  return <div className="table-scroll" role="region" aria-label="Salonlara göre bugünkü program" tabIndex="0">
    <table className="day-board">
      <thead><tr><th scope="col">Salon</th>{hours.map((hour) => <th scope="col" key={hour}>{String(hour).padStart(2, '0')}</th>)}</tr></thead>
      <tbody>{rooms.map((room) => <tr key={room}>
        <th scope="row">{room}</th>
        {hours.map((hour) => <td key={hour}>{sessions.filter((session) => session.room === room && hourOf(session) === hour).map((session) =>
          <div key={session.id} className={`board-item tone-${lessonTone(session.lesson)} ${session.id === nextId ? 'is-next' : ''}`}>
            <strong>{session.time}</strong><span>{session.lesson}</span><span>{session.trainer}</span>
          </div>)}</td>)}
      </tr>)}</tbody>
    </table>
  </div>;
}
