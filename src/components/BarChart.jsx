// Sütun grafiği. items: [{ value, short, long }]. Üzerine gelinen sütunun değeri başlıkta görünür.
import { useState } from 'react';

export default function BarChart({ title, items, format, unit }) {
  const [active, setActive] = useState(null);
  const shown = active ?? items.length - 1; // hiçbiri seçili değilse son sütun
  const max = Math.max(1, ...items.map((item) => item.value));

  return (
    <figure className="chart" onMouseLeave={() => setActive(null)}>
      <figcaption>
        <h2>{title}</h2>
        <p aria-live="polite">
          <strong>{format(items[shown].value)}</strong> <span className="muted">{items[shown].long}</span>
        </p>
      </figcaption>
      <div className="bars">
        {items.map((item, index) => (
          <button
            type="button"
            key={item.long}
            className={index === shown ? 'bar on' : 'bar'}
            aria-label={`${item.long}: ${format(item.value)}`}
            onMouseEnter={() => setActive(index)}
            onFocus={() => setActive(index)}
            onBlur={() => setActive(null)}
            onClick={() => setActive(index)}
          >
            <span className="bar-space">
              <span className="bar-fill" style={{ height: `${(item.value / max) * 100}%` }} />
            </span>
            <span className="bar-label">{item.short}</span>
          </button>
        ))}
      </div>
      <details>
        <summary>Tablo olarak göster</summary>
        <table>
          <thead><tr><th>Dönem</th><th className="num">{unit}</th></tr></thead>
          <tbody>
            {items.map((item) => (
              <tr key={item.long}>
                <td>{item.long}</td>
                <td className="num">{format(item.value)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </details>
    </figure>
  );
}
