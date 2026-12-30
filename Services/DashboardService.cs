using StudioManagement.DTOs;

namespace StudioManagement.Services;

// Genel Bakış'taki bütün sayılar gerçek kayıtlardan hesaplanır.
public class DashboardService(
    MemberService members,
    PaymentService payments,
    SessionService sessions,
    CheckInService checkIns,
    GymClock clock)
{
    public DashboardDto GetDashboard()
    {
        var today = clock.Today;
        var allMembers = members.GetMembers();
        var activeMembers = allMembers.Where(member => member.IsActive && member.Status == "active").ToList();
        var revenue = GetMonthlyRevenue(6);
        var dailyCheckIns = checkIns.GetDailyCounts(7);

        // Üyeliği 14 gün içinde bitenler, en yakın olan önce.
        var expiring = activeMembers
            .Where(member => member.Membership!.DaysLeft <= 14)
            .OrderBy(member => member.Membership!.DaysLeft)
            .ToList();

        return new DashboardDto(
            Today: today,
            ActiveMembers: activeMembers.Count,
            CheckInsToday: dailyCheckIns.Last().Count,
            RevenueThisMonth: revenue.Last().Total,
            Outstanding: allMembers.Sum(member => member.Balance),
            Revenue: revenue,
            CheckIns: dailyCheckIns,
            Expiring: expiring,
            Sessions: sessions.GetSessions(today, today));
    }

    // Bu ay dahil son ayların tahsilat toplamları.
    private List<MonthTotalDto> GetMonthlyRevenue(int monthCount)
    {
        var allPayments = payments.GetAll();
        var result = new List<MonthTotalDto>();
        for (var i = monthCount - 1; i >= 0; i--)
        {
            var month = clock.Today.AddMonths(-i).ToString("yyyy-MM");
            var total = allPayments.Where(payment => payment.PaidOn.ToString("yyyy-MM") == month).Sum(payment => payment.Amount);
            result.Add(new MonthTotalDto(month, total));
        }
        return result;
    }
}
