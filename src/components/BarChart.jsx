// Tek serili sütun grafiği. Değer, üzerine gelince veya klavyeyle odaklanınca görünür; tablo hali de vardır.
import { useState } from 'react';

export default function BarChart({ title, items, format, unit }) {
  const [active, setActive] = useState(null);
  const max = Math.max(1, ...items.map((x) => x.value));
  const shown = active ?? items.length - 1;
  return <figure className="chart" onMouseLeave={() => setActive(null)}>
    <figcaption><h2>{title}</h2><p aria-live="polite"><strong>{format(items[shown].value)}</strong> <span className="muted">{items[shown].long}</span></p></figcaption>
    <div className="bars">{items.map((item, i) => <button type="button" key={item.long} className={i === shown ? 'bar on' : 'bar'} aria-label={`${item.long}: ${format(item.value)}`}
      onMouseEnter={() => setActive(i)} onFocus={() => setActive(i)} onBlur={() => setActive(null)} onClick={() => setActive(i)}>
      <span className="bar-space"><span className="bar-fill" style={{ height: `${(item.value / max) * 100}%` }} /></span><span className="bar-label">{item.short}</span></button>)}</div>
    <details><summary>Tablo olarak göster</summary><table><thead><tr><th>Dönem</th><th className="num">{unit}</th></tr></thead><tbody>{items.map((x) => <tr key={x.long}><td>{x.long}</td><td className="num">{format(x.value)}</td></tr>)}</tbody></table></details>
  </figure>;
}
