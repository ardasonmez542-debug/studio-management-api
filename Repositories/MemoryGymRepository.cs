using StudioManagement.Models;

namespace StudioManagement.Repositories;

// Kayıtları uygulama belleğinde tutar. API kapanınca değişiklikler silinir.
public class MemoryGymRepository : IGymRepository
{
    private readonly object gate = new();
    private readonly List<Member> members = [];
    private readonly List<Plan> plans = [];
    private readonly List<Room> rooms = [];
    private readonly List<Trainer> trainers = [];
    private readonly List<ClassType> classTypes = [];
    private readonly List<Membership> memberships = [];
    private readonly List<Payment> payments = [];
    private readonly List<CheckIn> checkIns = [];
    private readonly List<Session> sessions = [];
    private readonly List<Booking> bookings = [];
    private int lastId;

    public IReadOnlyList<Member> GetMembers() => Read(members);
    public Member SaveMember(Member x) => Save(members, x, x.Id, m => m.Id, id => x with { Id = id });
    public IReadOnlyList<Plan> GetPlans() => Read(plans);
    public Plan SavePlan(Plan x) => Save(plans, x, x.Id, p => p.Id, id => x with { Id = id });
    public IReadOnlyList<Room> GetRooms() => Read(rooms);
    public Room SaveRoom(Room x) => Save(rooms, x, x.Id, r => r.Id, id => x with { Id = id });
    public void DeleteRoom(int id) => Delete(rooms, x => x.Id == id);
    public IReadOnlyList<Trainer> GetTrainers() => Read(trainers);
    public Trainer SaveTrainer(Trainer x) => Save(trainers, x, x.Id, t => t.Id, id => x with { Id = id });
    public void DeleteTrainer(int id) => Delete(trainers, x => x.Id == id);
    public IReadOnlyList<ClassType> GetClassTypes() => Read(classTypes);
    public ClassType SaveClassType(ClassType x) => Save(classTypes, x, x.Id, c => c.Id, id => x with { Id = id });
    public void DeleteClassType(int id) => Delete(classTypes, x => x.Id == id);

    public IReadOnlyList<Membership> GetMemberships(int? memberId = null) =>
        Read(memberships, x => memberId is null || x.MemberId == memberId);
    public Membership AddMembership(Membership x, Payment? firstPayment)
    {
        lock (gate)
        {
            var saved = Save(memberships, x, 0, m => m.Id, id => x with { Id = id });
            if (firstPayment is not null) AddPayment(firstPayment with { MembershipId = saved.Id });
            return saved;
        }
    }
    public void CancelMembership(int id, DateOnly on)
    {
        lock (gate)
        {
            var index = memberships.FindIndex(x => x.Id == id);
            if (index < 0) throw new KeyNotFoundException("Üyelik bulunamadı.");
            memberships[index] = memberships[index] with { CancelledOn = on };
        }
    }

    public IReadOnlyList<Payment> GetPayments() => Read(payments);
    public Payment AddPayment(Payment x) => Save(payments, x, 0, p => p.Id, id => x with { Id = id });

    public IReadOnlyList<CheckIn> GetCheckIns(DateTime fromUtc, DateTime toUtc, int? memberId = null) =>
        Read(checkIns, x => x.At >= fromUtc && x.At < toUtc && (memberId is null || x.MemberId == memberId))
            .OrderByDescending(x => x.At).ToArray();
    public CheckIn AddCheckIn(CheckIn x) => Save(checkIns, x, 0, c => c.Id, id => x with { Id = id });
    public void DeleteCheckIn(int id) => Delete(checkIns, x => x.Id == id);

    public IReadOnlyList<Session> GetSessions(DateOnly? from = null, DateOnly? to = null) =>
        Read(sessions, x => (from is null || x.Date >= from) && (to is null || x.Date <= to))
            .OrderBy(x => x.Date).ThenBy(x => x.StartsAt).ThenBy(x => x.Id).ToArray();
    public Session? GetSession(int id) => Read(sessions, x => x.Id == id).SingleOrDefault();
    public Session SaveSession(Session x) => Save(sessions, x, x.Id, s => s.Id, id => x with { Id = id });
    public void DeleteSession(int id)
    {
        lock (gate)
        {
            Delete(sessions, x => x.Id == id);
            bookings.RemoveAll(x => x.SessionId == id);
        }
    }

    public IReadOnlyList<Booking> GetBookings() => Read(bookings);
    public bool AddBooking(Booking booking)
    {
        lock (gate)
        {
            var session = GetSession(booking.SessionId) ?? throw new KeyNotFoundException("Ders bulunamadı.");
            if (bookings.Count(x => x.SessionId == booking.SessionId) >= session.Capacity) return false;
            bookings.Add(booking);
            return true;
        }
    }
    public void DeleteBooking(Booking booking) => Delete(bookings, x => x == booking);

    private T[] Read<T>(List<T> list, Func<T, bool>? filter = null)
    {
        lock (gate) return filter is null ? list.ToArray() : list.Where(filter).ToArray();
    }
    private T Save<T>(List<T> list, T item, int id, Func<T, int> getId, Func<int, T> withId)
    {
        lock (gate)
        {
            if (id == 0)
            {
                var saved = withId(++lastId);
                list.Add(saved);
                return saved;
            }
            var index = list.FindIndex(x => getId(x) == id);
            if (index < 0) throw new KeyNotFoundException("Kayıt bulunamadı.");
            return list[index] = item;
        }
    }
    private void Delete<T>(List<T> list, Predicate<T> match)
    {
        lock (gate) if (list.RemoveAll(match) == 0) throw new KeyNotFoundException("Kayıt bulunamadı.");
    }
}
