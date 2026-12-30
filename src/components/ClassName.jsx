// Ders adı ve yanındaki renkli nokta; her ders türünün rengi aynıdır.
export default function ClassName({ session }) {
  return (
    <strong>
      <span className={`dot c${session.classTypeId % 5}`} />
      {session.classType}
    </strong>
  );
}
