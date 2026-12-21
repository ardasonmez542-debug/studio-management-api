// Genel bakış sayılarını, sıradaki dersi ve bugünkü panoyu ayrı servislerden alır.
import { dateLabel, studioDate, studioTime } from '../api.js';
import useResource from '../hooks/useResource.js';
import { getRooms } from '../services/catalog.service.js';
import { getDashboardSummary } from '../services/dashboard.service.js';
import { getTodaySessions } from '../services/session.service.js';
import DayBoard from '../components/DayBoard.jsx';
import { Resource } from '../components/Feedback.jsx';
import Icon from '../components/Icon.jsx';
import ReformerArt from '../components/ReformerArt.jsx';
import ScheduleTable from '../components/ScheduleTable.jsx';
import StatCard from '../components/StatCard.jsx';

export default function HomePage() {
  const summary = useResource(getDashboardSummary);
  const sessions = useResource(getTodaySessions);
  const rooms = useResource(getRooms);
  const next = sessions.data?.find((session) => session.time >= studioTime());

  return <>
    <section className="hero" aria-labelledby="home-title">
      <div className="hero-copy">
        <p>{dateLabel(studioDate())}</p>
        <h1 id="home-title">Genel Bakış</h1>
        {sessions.data && <p className="hero-next">{next
          ? <>Sıradaki ders <strong>{next.time}</strong> {next.lesson}, {next.room}, {next.trainer}</>
          : sessions.data.length ? 'Bugünkü derslerin hepsi başladı.' : 'Bugün için planlanmış ders yok.'}</p>}
        <div className="hero-actions">
          <a className="button accent" href="#sessions/new"><Icon name="plus" size={18} /> Yeni oturum</a>
          <a className="button on-blue" href="#members/new"><Icon name="member-add" size={18} /> Yeni üye</a>
        </div>
      </div>
      <ReformerArt />
    </section>

    <section aria-label="Stüdyo özeti">
      <Resource resource={summary}>{(data) => <div className="stats">
        <StatCard label="Salon" value={data.rooms} href="#rooms" />
        <StatCard label="Üye" value={data.members} href="#members" />
        <StatCard label="Eğitmen" value={data.trainers} href="#trainers" />
      </div>}</Resource>
    </section>

    <section aria-labelledby="today-title">
      <div className="section-heading">
        <h2 id="today-title">Bugünkü dersler</h2>
        <div className="heading-actions">
          <button className="button secondary" type="button" onClick={() => { summary.reload(); sessions.reload(); rooms.reload(); }}><Icon name="refresh" size={17} /> Yenile</button>
          <a className="button secondary" href="#sessions">Tüm program <Icon name="arrow" size={16} /></a>
        </div>
      </div>
      <Resource resource={sessions} empty="Bugün için planlanmış ders yok. Yeni oturum ekleyebilir veya tüm programı açabilirsiniz.">
        {(data) => <Resource resource={rooms}>{(items) => <>
          <div className="wide-only"><DayBoard sessions={data} rooms={items.map((room) => room.name)} nextId={next?.id} /></div>
          <div className="narrow-only"><ScheduleTable sessions={data} /></div>
        </>}</Resource>}
      </Resource>
    </section>
  </>;
}
