using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Kapıdaki giriş kaydı: yalnızca geçerli üyeliği olan üye, günde bir kez.
public class CheckInService(IGymRepository repository, MemberService members, GymClock clock)
{
    public List<CheckInDto> GetDay(DateOnly? date)
    {
        return ToDtos(FindOnDay(date ?? clock.Today));
    }

    public List<CheckInDto> CheckIn(int memberId)
    {
        var member = members.Require(memberId);
        if (!member.IsActive)
            throw new ConflictException("Bu üye arşivde.");
        if (!members.HasMembershipOn(memberId, clock.Today))
            throw new ConflictException($"{member.Name}: geçerli üyelik yok, giriş kaydedilmedi.");
        if (FindOnDay(clock.Today, memberId).Count > 0)
            throw new ConflictException($"{member.Name} bugün zaten giriş yaptı.");

        repository.AddCheckIn(new CheckIn(0, memberId, DateTime.UtcNow));
        return GetDay(clock.Today);
    }

    public void Delete(int id)
    {
        repository.DeleteCheckIn(id);
    }

    // Üyenin son 90 gündeki girişlerinden en yeni 20 tanesi.
    public List<CheckInDto> GetRecentForMember(int memberId)
    {
        var from = clock.StartOf(clock.Today.AddDays(-90));
        var to = DateTime.UtcNow.AddMinutes(1);
        var recent = repository.GetCheckIns(from, to, memberId).Take(20).ToList();
        return ToDtos(recent);
    }

    // Genel Bakış grafiği: bugün dahil son günlerin giriş sayıları.
    public List<DayCountDto> GetDailyCounts(int days)
    {
        var today = clock.Today;
        var firstDay = today.AddDays(1 - days);
        var checkIns = repository.GetCheckIns(clock.StartOf(firstDay), clock.StartOf(today.AddDays(1)));

        var result = new List<DayCountDto>();
        for (var day = firstDay; day <= today; day = day.AddDays(1))
        {
            var count = checkIns.Count(checkIn => clock.LocalDate(checkIn.At) == day);
            result.Add(new DayCountDto(day, count));
        }
        return result;
    }

    private List<CheckIn> FindOnDay(DateOnly day, int? memberId = null)
    {
        return repository.GetCheckIns(clock.StartOf(day), clock.StartOf(day.AddDays(1)), memberId);
    }

    private List<CheckInDto> ToDtos(List<CheckIn> checkIns)
    {
        var names = repository.GetMembers().ToDictionary(member => member.Id, member => member.Name);
        return checkIns
            .Select(checkIn => new CheckInDto(checkIn.Id, checkIn.MemberId, names[checkIn.MemberId], checkIn.At))
            .ToList();
    }
}
