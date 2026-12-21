// Verilen başlığı ve sayıyı ilgili sayfaya giden bir bağlantıda gösterir; veri istemez.
export default function StatCard({ label, value, href }) {
  return <a className="stat" href={href}><strong>{value}</strong><span>{label}</span></a>;
}
