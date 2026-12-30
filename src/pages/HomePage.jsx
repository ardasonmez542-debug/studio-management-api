// Genel Bakış: dört sayı, iki grafik, bugünkü dersler ve üyeliği bitmek üzere olanlar.
import useResource from '../hooks/useResource.js';
import { dayMonth, longDate, money, monthLabel, shortMonth, shortWeekday, weekday } from '../format.js';
import { PageHeading, Resource } from '../components/Feedback.jsx';
import BarChart from '../components/BarChart.jsx';
import ClassName from '../components/ClassName.jsx';
import Icon from '../components/Icon.jsx';
import Rows from '../components/Rows.jsx';
import Seats from '../components/Seats.jsx';
import { getDashboard } from '../services/dashboard.service.js';

function Numbers({ data }) {
  return (
    <dl className="stats">
      <a href="#members"><dt>Aktif üye</dt><dd>{data.activeMembers}</dd></a>
      <a href="#check-in"><dt>Bugünkü giriş</dt><dd>{data.checkInsToday}</dd></a>
      <a href="#payments"><dt>Bu ay tahsilat</dt><dd>{money(data.revenueThisMonth)}</dd></a>
      <a href="#payments"><dt>Bekleyen ödeme</dt><dd>{money(data.outstanding)}</dd></a>
    </dl>
  );
}

function Charts({ data }) {
  const revenue = data.revenue.map((item) => ({
    value: item.total,
    short: shortMonth(item.month),
    long: monthLabel(item.month),
  }));
  const checkIns = data.checkIns.map((item) => ({
    value: item.count,
    short: shortWeekday(item.date),
    long: `${dayMonth(item.date)} ${weekday(item.date)}`,
  }));
  return (
    <div className="split">
      <section className="panel">
        <BarChart title="Aylık tahsilat" unit="Tutar" format={money} items={revenue} />
      </section>
      <section className="panel">
        <BarChart title="Son 7 gün giriş" unit="Giriş" format={(count) => `${count} giriş`} items={checkIns} />
      </section>
    </div>
  );
}

function TodaySessions({ sessions }) {
  return (
    <section className="panel">
      <div className="panel-heading">
        <h2>Bugünkü dersler</h2>
        <a className="link" href="#sessions">Programı aç</a>
      </div>
      <Rows items={sessions} empty="Bugün planlı ders yok.">
        {(session) => (
          <>
            <time>{session.time}</time>
            <span className="grow">
              <ClassName session={session} />
              <small>{session.trainer}, {session.room}</small>
            </span>
            <Seats booked={session.booked} capacity={session.capacity} />
          </>
        )}
      </Rows>
    </section>
  );
}

function ExpiringMembers({ members }) {
  return (
    <section className="panel">
      <div className="panel-heading"><h2>Üyeliği bitmek üzere</h2></div>
      <Rows items={members} empty="Önümüzdeki 14 günde biten üyelik yok.">
        {({ id, name, membership }) => (
          <>
            <a className="grow" href={`#members/${id}`}>
              <strong>{name}</strong>
              <small>{membership.plan}, {dayMonth(membership.endsOn)} tarihinde bitiyor</small>
            </a>
            <span className="days">{membership.daysLeft === 1 ? 'Son gün' : `${membership.daysLeft} gün`}</span>
          </>
        )}
      </Rows>
    </section>
  );
}

export default function HomePage() {
  const dashboard = useResource(getDashboard);
  return (
    <Resource resource={dashboard}>
      {(data) => (
        <>
          <PageHeading title="Genel Bakış" description={`${longDate(data.today)}, ${weekday(data.today)}`}>
            <a className="button secondary" href="#members/new"><Icon name="plus" />Yeni üye</a>
            <a className="button primary" href="#check-in"><Icon name="door" />Giriş kaydet</a>
          </PageHeading>
          <Numbers data={data} />
          <Charts data={data} />
          <div className="split">
            <TodaySessions sessions={data.sessions} />
            <ExpiringMembers members={data.expiring} />
          </div>
        </>
      )}
    </Resource>
  );
}
