using StudioManagement.Models;

namespace StudioManagement.Repositories;

// Veri erişim sözleşmesi. Servisler verinin bellekten mi Supabase'den mi geldiğini bilmez.
// Save metotları Id = 0 ise ekler, değilse günceller; kaydedilen kaydı döndürür.
public interface IGymRepository
{
    IReadOnlyList<Member> GetMembers();
    Member SaveMember(Member member);

    IReadOnlyList<Plan> GetPlans();
    Plan SavePlan(Plan plan);

    IReadOnlyList<Room> GetRooms();
    Room SaveRoom(Room room);
    void DeleteRoom(int id);

    IReadOnlyList<Trainer> GetTrainers();
    Trainer SaveTrainer(Trainer trainer);
    void DeleteTrainer(int id);

    IReadOnlyList<ClassType> GetClassTypes();
    ClassType SaveClassType(ClassType classType);
    void DeleteClassType(int id);

    IReadOnlyList<Membership> GetMemberships(int? memberId = null);
    // Üyelik ve ilk ödeme birlikte kaydedilir; biri başarısızsa ikisi de kaydedilmez.
    Membership AddMembership(Membership membership, Payment? firstPayment);
    void CancelMembership(int id, DateOnly on);

    IReadOnlyList<Payment> GetPayments();
    Payment AddPayment(Payment payment);

    IReadOnlyList<CheckIn> GetCheckIns(DateTime fromUtc, DateTime toUtc, int? memberId = null);
    CheckIn AddCheckIn(CheckIn checkIn);
    void DeleteCheckIn(int id);

    IReadOnlyList<Session> GetSessions(DateOnly? from = null, DateOnly? to = null);
    Session? GetSession(int id);
    Session SaveSession(Session session);
    void DeleteSession(int id);

    IReadOnlyList<Booking> GetBookings();
    // Kontenjan doluysa false döner.
    bool AddBooking(Booking booking);
    void DeleteBooking(Booking booking);
}
