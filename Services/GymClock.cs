namespace StudioManagement.Services;

// "Bugün" hesabı, sunucu nerede çalışırsa çalışsın İstanbul saatine göre yapılır.
public class GymClock
{
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");

    public DateOnly Today => LocalDate(DateTime.UtcNow);
    public DateOnly LocalDate(DateTime utc) => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(utc, Zone));
    public DateTime ToUtc(DateOnly date, TimeOnly time) => TimeZoneInfo.ConvertTimeToUtc(date.ToDateTime(time), Zone);
    public DateTime StartOf(DateOnly date) => ToUtc(date, TimeOnly.MinValue);
}
