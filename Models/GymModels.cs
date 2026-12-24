namespace StudioManagement.Models;

// Veritabanındaki tabloların C# karşılıkları. Id = 0, henüz kaydedilmemiş kayıt demektir.
public record Member(int Id, string Name, string Phone, string Email, DateOnly JoinedOn, string Notes, bool IsActive);
public record Plan(int Id, string Name, int Months, decimal Price, bool IsActive);
public record Room(int Id, string Name, int Capacity);
public record Trainer(int Id, string Name, string Specialty, string Phone);
public record ClassType(int Id, string Name);

// Fiyat satış anında kopyalanır; paket fiyatı sonradan değişse de eski satış değişmez.
public record Membership(int Id, int MemberId, int PlanId, DateOnly StartsOn, DateOnly EndsOn, decimal Price, DateOnly? CancelledOn);
public record Payment(int Id, int MembershipId, decimal Amount, DateOnly PaidOn, string Method);

public record CheckIn(int Id, int MemberId, DateTime At);
public record Session(int Id, DateOnly Date, TimeOnly StartsAt, int DurationMinutes, int ClassTypeId, int RoomId, int TrainerId, int Capacity);
public record Booking(int SessionId, int MemberId);
