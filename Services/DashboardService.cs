using StudioManagement.DTOs;

namespace StudioManagement.Services;

// Genel Bakış'taki bütün sayılar gerçek kayıtlardan hesaplanır.
public class DashboardService(MemberService members, SessionService sessions, CheckInService checkIns, GymClock clock)
{
    public DashboardDto Get()
    {
        var today = clock.Today;
        var all = members.GetMembers();
        var visible = all.Where(x => x.IsActive).ToArray();
        var totals = members.GetPayments().GroupBy(x => x.PaidOn.ToString("yyyy-MM")).ToDictionary(x => x.Key, x => x.Sum(p => p.Amount));
        var revenue = Enumerable.Range(0, 6).Select(i => today.AddMonths(i - 5).ToString("yyyy-MM"))
            .Select(x => new MonthTotalDto(x, totals.GetValueOrDefault(x))).ToArray();
        var week = checkIns.GetLastDays(7);
        return new DashboardDto(today, visible.Count(x => x.Status == "active"), week[^1].Count, revenue[^1].Total,
            all.Sum(x => x.Balance), revenue, week,
            visible.Where(x => x.Status == "active" && x.Membership!.DaysLeft <= 14).OrderBy(x => x.Membership!.DaysLeft).ToArray(),
            sessions.GetSessions(today, today));
    }
}
