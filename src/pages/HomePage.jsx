import useResource from '../hooks/useResource.js';
import { dayMonth, longDate, money, monthLabel, shortMonth, shortWeekday, weekday } from '../api.js';
import { PageHeading, Resource } from '../components/Feedback.jsx';
import { Seats } from '../components/Bits.jsx';
import BarChart from '../components/BarChart.jsx';
import Icon from '../components/Icon.jsx';
import { getDashboard } from '../services/dashboard.service.js';

export default function HomePage() {
  const board = useResource(getDashboard);
  return <Resource resource={board}>{(data) => <>
    <PageHeading title="Genel Bakış" description={`${longDate(data.today)}, ${weekday(data.today)}`}>
      <a className="button secondary" href="#members/new"><Icon name="plus" />Yeni üye</a>
      <a className="button primary" href="#check-in"><Icon name="door" />Giriş kaydet</a>
    </PageHeading>
    <dl className="stats">
      <a href="#members"><dt>Aktif üye</dt><dd>{data.activeMembers}</dd></a>
      <a href="#check-in"><dt>Bugünkü giriş</dt><dd>{data.checkInsToday}</dd></a>
      <a href="#payments"><dt>Bu ay tahsilat</dt><dd>{money(data.revenueThisMonth)}</dd></a>
      <a href="#payments"><dt>Bekleyen ödeme</dt><dd>{money(data.outstanding)}</dd></a>
    </dl>
    <div className="split">
      <section className="panel"><BarChart title="Aylık tahsilat" unit="Tutar" format={money} items={data.revenue.map((x) => ({ value: x.total, short: shortMonth(x.month), long: monthLabel(x.month) }))} /></section>
      <section className="panel"><BarChart title="Son 7 gün giriş" unit="Giriş" format={(x) => `${x} giriş`} items={data.checkIns.map((x) => ({ value: x.count, short: shortWeekday(x.date), long: `${dayMonth(x.date)} ${weekday(x.date)}` }))} /></section>
    </div>
    <div className="split">
      <section className="panel"><div className="panel-heading"><h2>Bugünkü dersler</h2><a className="link" href="#sessions">Programı aç</a></div>
        {data.sessions.length === 0 ? <p className="muted">Bugün planlı ders yok.</p> : <ul className="rows">{data.sessions.map((x) => <li key={x.id}><time>{x.time}</time><span className="grow"><strong><span className={`dot c${x.classTypeId % 5}`} />{x.classType}</strong><small>{x.trainer}, {x.room}</small></span><Seats {...x} /></li>)}</ul>}
      </section>
      <section className="panel"><div className="panel-heading"><h2>Üyeliği bitmek üzere</h2></div>
        {data.expiring.length === 0 ? <p className="muted">Önümüzdeki 14 günde biten üyelik yok.</p> : <ul className="rows">{data.expiring.map((x) => <li key={x.id}><a className="grow" href={`#members/${x.id}`}><strong>{x.name}</strong><small>{x.membership.plan}, {dayMonth(x.membership.endsOn)} tarihinde bitiyor</small></a><span className="days">{x.membership.daysLeft === 1 ? 'Son gün' : `${x.membership.daysLeft} gün`}</span></li>)}</ul>}
      </section>
    </div>
  </>}</Resource>;
}
