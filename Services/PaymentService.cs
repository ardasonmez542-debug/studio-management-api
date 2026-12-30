using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Tahsilatlar ve bekleyen borçlar.
public class PaymentService(IGymRepository repository, MemberService members, MembershipService memberships, GymClock clock)
{
    private static readonly string[] Methods = ["Nakit", "Kart", "Havale"];

    public MemberDto Add(int membershipId, PaymentRequest request)
    {
        var memberId = memberships.Require(membershipId).MemberId;
        var membership = members.GetMemberships(memberId).Single(membership => membership.Id == membershipId);

        CheckAmountAndMethod(request.Amount, request.Method);
        if (request.Amount > membership.Balance)
            throw new ConflictException($"Ödeme, kalan {membership.Balance:0.##} TL borcu aşamaz.");

        repository.AddPayment(new Payment(0, membershipId, request.Amount, clock.Today, request.Method));
        return members.GetMember(memberId);
    }

    // Bütün ödemeler, üye ve paket adıyla birlikte; en yeni önce.
    public List<PaymentDto> GetAll()
    {
        var membershipsById = repository.GetMemberships().ToDictionary(membership => membership.Id);
        var memberNames = repository.GetMembers().ToDictionary(member => member.Id, member => member.Name);
        var planNames = repository.GetPlans().ToDictionary(plan => plan.Id, plan => plan.Name);

        var result = new List<PaymentDto>();
        foreach (var payment in repository.GetPayments())
        {
            var membership = membershipsById[payment.MembershipId];
            result.Add(new PaymentDto(
                payment.Id,
                payment.MembershipId,
                membership.MemberId,
                memberNames[membership.MemberId],
                planNames[membership.PlanId],
                payment.Amount,
                payment.PaidOn,
                payment.Method));
        }
        return result
            .OrderByDescending(payment => payment.PaidOn)
            .ThenByDescending(payment => payment.Id)
            .ToList();
    }

    public List<PaymentDto> GetForMember(int memberId)
    {
        return GetAll().Where(payment => payment.MemberId == memberId).ToList();
    }

    // Bir ayın tahsilatları (örnek: "2026-12") ve borcu olan üyeler.
    public PaymentsDto GetMonth(string? month)
    {
        month ??= clock.Today.ToString("yyyy-MM");
        if (!DateOnly.TryParseExact(month + "-01", "yyyy-MM-dd", out _))
            throw new ValidationException("Ay yyyy-MM biçiminde olmalıdır.");

        var payments = GetAll().Where(payment => payment.PaidOn.ToString("yyyy-MM") == month).ToList();
        var total = payments.Sum(payment => payment.Amount);
        var debtors = members.GetMembers()
            .Where(member => member.Balance > 0)
            .OrderByDescending(member => member.Balance)
            .ToList();
        return new PaymentsDto(month, total, payments, debtors);
    }

    public static void CheckAmountAndMethod(decimal amount, string method)
    {
        if (decimal.Round(amount, 2) != amount) throw new ValidationException("Tutar en fazla iki ondalık basamaklı olabilir.");
        if (!Methods.Contains(method)) throw new ValidationException("Ödeme yöntemi Nakit, Kart veya Havale olmalıdır.");
    }
}
