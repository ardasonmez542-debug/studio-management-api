using StudioManagement.Models;

namespace StudioManagement.Repositories;

// Kayıtları bellekte tutar: internet gerekmez, API kapanınca değişiklikler silinir.
// Her tablo, "Id -> kayıt" biçiminde sıralı bir sözlüktür.
public class MemoryGymRepository : IGymRepository
{
    private readonly SortedDictionary<int, Member> members = [];
    private readonly SortedDictionary<int, Plan> plans = [];
    private readonly SortedDictionary<int, Room> rooms = [];
    private readonly SortedDictionary<int, Trainer> trainers = [];
    private readonly SortedDictionary<int, ClassType> classTypes = [];
    private readonly SortedDictionary<int, Membership> memberships = [];
    private readonly SortedDictionary<int, Payment> payments = [];
    private readonly SortedDictionary<int, CheckIn> checkIns = [];
    private readonly SortedDictionary<int, Session> sessions = [];
    private readonly List<Booking> bookings = [];
    private int lastId;

    // Aynı anda gelen iki istek tabloları bozmasın diye işlemler sırayla yapılır (lock).
    private readonly object gate = new();

    // ---- Üyeler ----
    public List<Member> GetMembers() => ReadAll(members);
    public Member SaveMember(Member member) => Save(members, member.Id, id => member with { Id = id });

    // ---- Paketler ----
    public List<Plan> GetPlans() => ReadAll(plans);
    public Plan SavePlan(Plan plan) => Save(plans, plan.Id, id => plan with { Id = id });

    // ---- Salonlar ----
    public List<Room> GetRooms() => ReadAll(rooms);
    public Room SaveRoom(Room room) => Save(rooms, room.Id, id => room with { Id = id });
    public void DeleteRoom(int id) => Delete(rooms, id);

    // ---- Eğitmenler ----
    public List<Trainer> GetTrainers() => ReadAll(trainers);
    public Trainer SaveTrainer(Trainer trainer) => Save(trainers, trainer.Id, id => trainer with { Id = id });
    public void DeleteTrainer(int id) => Delete(trainers, id);

    // ---- Ders türleri ----
    public List<ClassType> GetClassTypes() => ReadAll(classTypes);
    public ClassType SaveClassType(ClassType classType) => Save(classTypes, classType.Id, id => classType with { Id = id });
    public void DeleteClassType(int id) => Delete(classTypes, id);

    // ---- Üyelikler ve ödemeler ----
    public List<Membership> GetMemberships(int? memberId = null)
    {
        var all = ReadAll(memberships);
        if (memberId is null) return all;
        return all.Where(membership => membership.MemberId == memberId).ToList();
    }

    public Membership AddMembership(Membership membership, Payment? firstPayment)
    {
        lock (gate)
        {
            var saved = Save(memberships, 0, id => membership with { Id = id });
            if (firstPayment is not null) AddPayment(firstPayment with { MembershipId = saved.Id });
            return saved;
        }
    }

    public void CancelMembership(int id, DateOnly on)
    {
        lock (gate)
        {
            if (!memberships.ContainsKey(id)) throw NotFound();
            memberships[id] = memberships[id] with { CancelledOn = on };
        }
    }

    public List<Payment> GetPayments() => ReadAll(payments);
    public Payment AddPayment(Payment payment) => Save(payments, 0, id => payment with { Id = id });

    // ---- Girişler ----
    public List<CheckIn> GetCheckIns(DateTime fromUtc, DateTime toUtc, int? memberId = null)
    {
        return ReadAll(checkIns)
            .Where(checkIn => checkIn.At >= fromUtc && checkIn.At < toUtc)
            .Where(checkIn => memberId is null || checkIn.MemberId == memberId)
            .OrderByDescending(checkIn => checkIn.At)
            .ToList();
    }

    public CheckIn AddCheckIn(CheckIn checkIn) => Save(checkIns, 0, id => checkIn with { Id = id });
    public void DeleteCheckIn(int id) => Delete(checkIns, id);

    // ---- Dersler ----
    public List<Session> GetSessions(DateOnly? from = null, DateOnly? to = null)
    {
        return ReadAll(sessions)
            .Where(session => from is null || session.Date >= from)
            .Where(session => to is null || session.Date <= to)
            .OrderBy(session => session.Date)
            .ThenBy(session => session.StartsAt)
            .ToList();
    }

    public Session? GetSession(int id)
    {
        lock (gate) return sessions.GetValueOrDefault(id);
    }

    public Session SaveSession(Session session) => Save(sessions, session.Id, id => session with { Id = id });

    public void DeleteSession(int id)
    {
        lock (gate)
        {
            Delete(sessions, id);
            bookings.RemoveAll(booking => booking.SessionId == id);
        }
    }

    // ---- Rezervasyonlar ----
    public List<Booking> GetBookings()
    {
        lock (gate) return bookings.ToList();
    }

    public bool AddBooking(Booking booking)
    {
        lock (gate)
        {
            var session = GetSession(booking.SessionId) ?? throw NotFound();
            var booked = bookings.Count(x => x.SessionId == booking.SessionId);
            if (booked >= session.Capacity) return false;
            bookings.Add(booking);
            return true;
        }
    }

    public void DeleteBooking(Booking booking)
    {
        lock (gate)
        {
            if (!bookings.Remove(booking)) throw NotFound();
        }
    }

    // ---- Bütün tabloların kullandığı ortak işlemler ----
    private List<T> ReadAll<T>(SortedDictionary<int, T> table)
    {
        lock (gate) return table.Values.ToList();
    }

    private T Save<T>(SortedDictionary<int, T> table, int id, Func<int, T> recordWithId)
    {
        lock (gate)
        {
            if (id == 0) id = ++lastId;
            else if (!table.ContainsKey(id)) throw NotFound();

            table[id] = recordWithId(id);
            return table[id];
        }
    }

    private void Delete<T>(SortedDictionary<int, T> table, int id)
    {
        lock (gate)
        {
            if (!table.Remove(id)) throw NotFound();
        }
    }

    private static KeyNotFoundException NotFound() => new("Kayıt bulunamadı.");
}
