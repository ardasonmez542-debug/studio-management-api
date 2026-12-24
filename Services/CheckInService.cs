using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Kapıdaki giriş kaydı: yalnızca geçerli üyeliği olan üye, günde bir kez.
public class CheckInService(IGymRepository repository, MemberService members, GymClock clock)
{
    public IReadOnlyList<CheckInDto> GetDay(DateOnly? date)
    {
        var day = date ?? clock.Today;
        return ToDtos(repository.GetCheckIns(clock.StartOf(day), clock.StartOf(day.AddDays(1))));
    }
    public IReadOnlyList<CheckInDto> CheckIn(int memberId)
    {
        var member = members.Require(memberId);
        var today = clock.Today;
        if (!member.IsActive) throw new ConflictException("Bu üye arşivde.");
        if (!members.HasMembershipOn(memberId, today)) throw new ConflictException($"{member.Name}: geçerli üyelik yok, giriş kaydedilmedi.");
        if (repository.GetCheckIns(clock.StartOf(today), clock.StartOf(today.AddDays(1)), memberId).Count > 0)
            throw new ConflictException($"{member.Name} bugün zaten giriş yaptı.");
        repository.AddCheckIn(new CheckIn(0, memberId, DateTime.UtcNow));
        return GetDay(today);
    }
    public void Delete(int id) => repository.DeleteCheckIn(id);
    internal IReadOnlyList<CheckInDto> GetRecentFor(int memberId) =>
        ToDtos(repository.GetCheckIns(clock.StartOf(clock.Today.AddDays(-90)), DateTime.UtcNow.AddMinutes(1), memberId).Take(20).ToArray());
    internal IReadOnlyList<DayCountDto> GetLastDays(int days)
    {
        var first = clock.Today.AddDays(1 - days);
        var counts = repository.GetCheckIns(clock.StartOf(first), clock.StartOf(clock.Today.AddDays(1)))
            .CountBy(x => clock.LocalDate(x.At)).ToDictionary();
        return Enumerable.Range(0, days).Select(first.AddDays).Select(x => new DayCountDto(x, counts.GetValueOrDefault(x))).ToArray();
    }
    private CheckInDto[] ToDtos(IReadOnlyList<CheckIn> items)
    {
        var names = repository.GetMembers().ToDictionary(x => x.Id, x => x.Name);
        return items.Select(x => new CheckInDto(x.Id, x.MemberId, names[x.MemberId], x.At)).ToArray();
    }
}
