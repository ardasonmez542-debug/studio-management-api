using StudioManagement.Models;

namespace StudioManagement.Repositories;

// Veri erişim sözleşmesi. Servisler verinin bellekten mi Supabase'den mi geldiğini bilmez.
// Save metotları Id = 0 ise yeni kayıt ekler, değilse var olanı günceller; kaydedilen kaydı döndürür.
public interface IGymRepository
{
    List<Member> GetMembers();
    Member SaveMember(Member member);

    List<Plan> GetPlans();
    Plan SavePlan(Plan plan);

    List<Room> GetRooms();
    Room SaveRoom(Room room);
    void DeleteRoom(int id);

    List<Trainer> GetTrainers();
    Trainer SaveTrainer(Trainer trainer);
    void DeleteTrainer(int id);

    List<ClassType> GetClassTypes();
    ClassType SaveClassType(ClassType classType);
    void DeleteClassType(int id);

    List<Membership> GetMemberships(int? memberId = null);
    // Üyelik ve ilk ödeme birlikte kaydedilir; biri başarısızsa ikisi de kaydedilmez.
    Membership AddMembership(Membership membership, Payment? firstPayment);
    void CancelMembership(int id, DateOnly on);

    List<Payment> GetPayments();
    Payment AddPayment(Payment payment);

    List<CheckIn> GetCheckIns(DateTime fromUtc, DateTime toUtc, int? memberId = null);
    CheckIn AddCheckIn(CheckIn checkIn);
    void DeleteCheckIn(int id);

    List<Session> GetSessions(DateOnly? from = null, DateOnly? to = null);
    Session? GetSession(int id);
    Session SaveSession(Session session);
    void DeleteSession(int id);

    List<Booking> GetBookings();
    // Kontenjan doluysa false döner.
    bool AddBooking(Booking booking);
    void DeleteBooking(Booking booking);
}
