// Dersin doluluğu: küçük bir çubuk ve "8/14" yazısı.
export default function Seats({ booked, capacity }) {
  const percent = Math.min(100, (booked / capacity) * 100);
  return (
    <span className="seats">
      <span className="seat-bar"><span style={{ width: `${percent}%` }} /></span>
      {booked === capacity ? 'Dolu' : `${booked}/${capacity}`}
    </span>
  );
}
