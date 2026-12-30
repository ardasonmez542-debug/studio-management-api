using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Paket satışı ve üyelik iptali.
public class MembershipService(IGymRepository repository, MemberService members, GymClock clock)
{
    public MemberDto Sell(int memberId, MembershipRequest request)
    {
        var member = members.Require(memberId);
        if (!member.IsActive) throw new ConflictException("Arşivdeki üyeye paket satılamaz. Önce üyeyi arşivden çıkarın.");

        var plan = repository.GetPlans().FirstOrDefault(plan => plan.Id == request.PlanId);
        if (plan is null) throw new ValidationException("Seçilen paket mevcut değil.");
        if (!plan.IsActive) throw new ConflictException("Bu paket satışa kapalı.");

        var startsOn = request.StartsOn!.Value;
        if (startsOn < clock.Today.AddYears(-1) || startsOn > clock.Today.AddYears(1))
            throw new ValidationException("Başlangıç tarihi bugünden en fazla bir yıl uzakta olabilir.");
        // 1 Ocak'ta başlayan aylık paket 31 Ocak'ta biter.
        var endsOn = startsOn.AddMonths(plan.Months).AddDays(-1);
        CheckNoOverlap(memberId, startsOn, endsOn);

        PaymentService.CheckAmountAndMethod(request.PaidNow, request.Method);
        if (request.PaidNow > plan.Price) throw new ValidationException("Alınan tutar paket fiyatını aşamaz.");

        var membership = new Membership(0, memberId, plan.Id, startsOn, endsOn, plan.Price, null);
        Payment? firstPayment = null;
        if (request.PaidNow > 0) firstPayment = new Payment(0, 0, request.PaidNow, clock.Today, request.Method);

        repository.AddMembership(membership, firstPayment);
        return members.GetMember(memberId);
    }

    public MemberDto Cancel(int id)
    {
        var membership = Require(id);
        if (membership.CancelledOn is not null) throw new ConflictException("Bu üyelik zaten iptal edilmiş.");
        if (membership.EndsOn < clock.Today) throw new ConflictException("Süresi dolmuş üyelik iptal edilemez.");

        repository.CancelMembership(id, clock.Today);
        return members.GetMember(membership.MemberId);
    }

    // Üyeliği bulur; yoksa 404 döner.
    public Membership Require(int id)
    {
        return repository.GetMemberships().FirstOrDefault(membership => membership.Id == id)
            ?? throw new KeyNotFoundException("Üyelik bulunamadı.");
    }

    // Bir üyenin iki üyeliği aynı tarihlere denk gelemez.
    private void CheckNoOverlap(int memberId, DateOnly startsOn, DateOnly endsOn)
    {
        var overlap = repository.GetMemberships(memberId).FirstOrDefault(membership =>
            membership.CancelledOn is null && membership.StartsOn <= endsOn && startsOn <= membership.EndsOn);
        if (overlap is null) return;

        var nextStart = overlap.EndsOn.AddDays(1);
        throw new ConflictException(
            $"Üyenin {overlap.StartsOn:dd.MM.yyyy} - {overlap.EndsOn:dd.MM.yyyy} arasında üyeliği var. " +
            $"Yeni paket {nextStart:dd.MM.yyyy} tarihinde başlayabilir.");
    }
}
