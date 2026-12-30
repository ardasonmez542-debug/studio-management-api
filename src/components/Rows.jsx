// Alt alta satırlar. Liste boşsa yerine açıklama yazısı çıkar.
export default function Rows({ items, empty, children }) {
  if (items.length === 0) return <p className="muted">{empty}</p>;
  return (
    <ul className="rows">
      {items.map((item) => <li key={item.id}>{children(item)}</li>)}
    </ul>
  );
}
