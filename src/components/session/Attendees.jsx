// Dersin katılımcıları: listeler, üye ekler ve çıkarır.
import { useCallback, useState } from 'react';
import useResource from '../../hooks/useResource.js';
import { gymDate } from '../../format.js';
import { ErrorMessage, Resource } from '../Feedback.jsx';
import MemberPicker from '../member/MemberPicker.jsx';
import { bookMember, cancelBooking, getAttendees } from '../../services/session.service.js';
import { getMembers } from '../../services/member.service.js';

export default function Attendees({ session, onChange }) {
  const attendees = useResource(useCallback((options) => getAttendees(session.id, options), [session.id]));
  const members = useResource(getMembers);
  const [error, setError] = useState(null);

  async function run(work) {
    setError(null);
    try {
      await work();
      attendees.reload();
      onChange();
      return true;
    } catch (failure) {
      setError(failure);
      return false;
    }
  }

  function showPicker(people) {
    if (session.date < gymDate()) return <p className="muted">Geçmiş derse rezervasyon eklenemez.</p>;
    if (people.length >= session.capacity) return <p className="muted">Ders dolu.</p>;

    const isBooked = (member) => people.some((person) => person.id === member.id);
    return (
      <Resource resource={members}>
        {(allMembers) => (
          <MemberPicker
            action="Ekle"
            label="Derse eklenecek üyeyi ara"
            limit={4}
            members={allMembers.filter((member) => member.isActive && !isBooked(member))}
            onPick={(member) => run(() => bookMember(session.id, member.id))}
          />
        )}
      </Resource>
    );
  }

  return (
    <Resource resource={attendees} allowEmpty>
      {(people) => (
        <>
          <h3>Katılımcılar <span className="muted">{people.length}/{session.capacity}</span></h3>
          {people.length === 0 && <p className="muted">Henüz rezervasyon yok.</p>}
          <ul className="rows">
            {people.map((person) => (
              <li key={person.id}>
                <a className="grow" href={`#members/${person.id}`}>{person.name}</a>
                <button type="button" className="button quiet" onClick={() => run(() => cancelBooking(session.id, person.id))}>
                  Çıkar<span className="visually-hidden"> {person.name}</span>
                </button>
              </li>
            ))}
          </ul>
          {showPicker(people)}
          <ErrorMessage error={error} />
        </>
      )}
    </Resource>
  );
}
