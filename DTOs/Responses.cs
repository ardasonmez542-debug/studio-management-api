namespace StudioManagement.DTOs;

// API'nin panele gönderdiği yanıtlar.

public record AdminDto(string Username);

public record PersonDto(int Id, string Name);

public record MembershipInfoDto(
    int Id,
    int MemberId,
    int PlanId,
    string Plan,
    DateOnly StartsOn,
    DateOnly EndsOn,
    string Status,
    int DaysLeft,
    decimal Price,
    decimal Paid,
    decimal Balance);

public record MemberDto(
    int Id,
    string Name,
    string Phone,
    string Email,
    DateOnly JoinedOn,
    string Notes,
    bool IsActive,
    string Status,
    decimal Balance,
    MembershipInfoDto? Membership);

public record PaymentDto(
    int Id,
    int MembershipId,
    int MemberId,
    string Member,
    string Plan,
    decimal Amount,
    DateOnly PaidOn,
    string Method);

public record CheckInDto(int Id, int MemberId, string Member, DateTime At);

public record SessionDto(
    int Id,
    DateOnly Date,
    string Time,
    string EndTime,
    int DurationMinutes,
    int ClassTypeId,
    string ClassType,
    int RoomId,
    string Room,
    int TrainerId,
    string Trainer,
    int Capacity,
    int Booked);

// Üye sayfası
public record MemberDetailDto(
    MemberDto Member,
    List<MembershipInfoDto> Memberships,
    List<PaymentDto> Payments,
    List<CheckInDto> CheckIns,
    List<SessionDto> Bookings);

// Ödemeler sayfası
public record PaymentsDto(string Month, decimal Total, List<PaymentDto> Payments, List<MemberDto> Debtors);

// Genel Bakış sayfası
public record MonthTotalDto(string Month, decimal Total);

public record DayCountDto(DateOnly Date, int Count);

public record DashboardDto(
    DateOnly Today,
    int ActiveMembers,
    int CheckInsToday,
    decimal RevenueThisMonth,
    decimal Outstanding,
    List<MonthTotalDto> Revenue,
    List<DayCountDto> CheckIns,
    List<MemberDto> Expiring,
    List<SessionDto> Sessions);
