using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Üyeler, üyelik satışları ve ödemeler. Üyelik durumu saklanmaz; tarihlerden her seferinde hesaplanır.
public class MemberService(IGymRepository repository, GymClock clock)
{
    private static readonly string[] Methods = ["Nakit", "Kart", "Havale"];

    public IReadOnlyList<MemberDto> GetMembers()
    {
        var memberships = GetMembershipInfos().ToLookup(x => x.MemberId, x => x.Info);
        return repository.GetMembers().Select(x => ToDto(x, memberships[x.Id].ToArray()))
            .OrderBy(x => x.Name, StringComparer.Create(new System.Globalization.CultureInfo("tr-TR"), true)).ToArray();
    }
    public MemberDto GetMember(int id)
    {
        var member = Require(id);
        return ToDto(member, GetMembershipInfos(id).Select(x => x.Info).ToArray());
    }
    public MemberDto Save(int id, MemberRequest request)
    {
        var name = request.Name.Trim();
        if (name.Length < 2) throw new ValidationException("Ad soyad en az 2 karakter olmalıdır.");
        var current = id == 0 ? new Member(0, "", "", "", clock.Today, "", true) : Require(id);
        var phone = request.Phone?.Trim() ?? "";
        // Aynı telefon iki üyede olursa resepsiyonda yanlış kişi seçilebilir.
        var digits = Digits(phone);
        if (digits != "" && repository.GetMembers().FirstOrDefault(x => x.Id != id && Digits(x.Phone) == digits) is { } other)
            throw new ConflictException($"Bu telefon {other.Name} adlı üyede kayıtlı.");
        var saved = repository.SaveMember(current with { Name = name, Phone = phone, Email = request.Email?.Trim() ?? "", Notes = request.Notes?.Trim() ?? "" });
        return GetMember(saved.Id);
    }
    public MemberDto SetActive(int id, bool active)
    {
        repository.SaveMember(Require(id) with { IsActive = active });
        return GetMember(id);
    }

    public MemberDto SellMembership(int memberId, MembershipRequest request)
    {
        var member = Require(memberId);
        if (!member.IsActive) throw new ConflictException("Arşivdeki üyeye paket satılamaz. Önce üyeyi arşivden çıkarın.");
        var plan = repository.GetPlans().FirstOrDefault(x => x.Id == request.PlanId) ?? throw new ValidationException("Seçilen paket mevcut değil.");
        if (!plan.IsActive) throw new ConflictException("Bu paket satışa kapalı.");
        var starts = request.StartsOn!.Value;
        if (starts < clock.Today.AddYears(-1) || starts > clock.Today.AddYears(1))
            throw new ValidationException("Başlangıç tarihi bugünden en fazla bir yıl uzakta olabilir.");
        var ends = starts.AddMonths(plan.Months).AddDays(-1);
        var overlap = repository.GetMemberships(memberId).FirstOrDefault(x => x.CancelledOn is null && x.StartsOn <= ends && starts <= x.EndsOn);
        if (overlap is not null)
            throw new ConflictException($"Üyenin {overlap.StartsOn:dd.MM.yyyy} - {overlap.EndsOn:dd.MM.yyyy} arasında üyeliği var. Yeni paket {overlap.EndsOn.AddDays(1):dd.MM.yyyy} tarihinde başlayabilir.");
        CheckMoney(request.PaidNow);
        CheckMethod(request.Method);
        if (request.PaidNow > plan.Price) throw new ValidationException("Alınan tutar paket fiyatını aşamaz.");
        repository.AddMembership(new Membership(0, memberId, plan.Id, starts, ends, plan.Price, null),
            request.PaidNow > 0 ? new Payment(0, 0, request.PaidNow, clock.Today, request.Method) : null);
        return GetMember(memberId);
    }
    public MemberDto CancelMembership(int membershipId)
    {
        var membership = RequireMembership(membershipId);
        if (membership.CancelledOn is not null) throw new ConflictException("Bu üyelik zaten iptal edilmiş.");
        if (membership.EndsOn < clock.Today) throw new ConflictException("Süresi dolmuş üyelik iptal edilemez.");
        repository.CancelMembership(membershipId, clock.Today);
        return GetMember(membership.MemberId);
    }
    public MemberDto AddPayment(int membershipId, PaymentRequest request)
    {
        var membership = RequireMembership(membershipId);
        var info = GetMembershipInfos(membership.MemberId).Single(x => x.Info.Id == membershipId).Info;
        CheckMoney(request.Amount);
        CheckMethod(request.Method);
        if (request.Amount > info.Balance) throw new ConflictException($"Ödeme, kalan {info.Balance:0.##} TL borcu aşamaz.");
        repository.AddPayment(new Payment(0, membershipId, request.Amount, clock.Today, request.Method));
        return GetMember(membership.MemberId);
    }

    // Ödeme listesi, her satırda üye ve paket adıyla birlikte; en yeni önce.
    public IReadOnlyList<PaymentDto> GetPayments()
    {
        var memberships = repository.GetMemberships().ToDictionary(x => x.Id);
        var members = repository.GetMembers().ToDictionary(x => x.Id, x => x.Name);
        var plans = repository.GetPlans().ToDictionary(x => x.Id, x => x.Name);
        return repository.GetPayments().Select(x =>
        {
            var membership = memberships[x.MembershipId];
            return new PaymentDto(x.Id, x.MembershipId, membership.MemberId, members[membership.MemberId], plans[membership.PlanId], x.Amount, x.PaidOn, x.Method);
        }).OrderByDescending(x => x.PaidOn).ThenByDescending(x => x.Id).ToArray();
    }
    public PaymentsDto GetPayments(string? month)
    {
        month ??= clock.Today.ToString("yyyy-MM");
        if (!DateOnly.TryParseExact(month + "-01", "yyyy-MM-dd", out _)) throw new ValidationException("Ay yyyy-MM biçiminde olmalıdır.");
        var payments = GetPayments().Where(x => x.PaidOn.ToString("yyyy-MM") == month).ToArray();
        return new PaymentsDto(month, payments.Sum(x => x.Amount), payments, GetMembers().Where(x => x.Balance > 0).OrderByDescending(x => x.Balance).ToArray());
    }

    internal IReadOnlyList<MembershipInfoDto> GetMemberships(int memberId) =>
        GetMembershipInfos(memberId).Select(x => x.Info).OrderByDescending(x => x.StartsOn).ToArray();
    internal Member Require(int id) => repository.GetMembers().FirstOrDefault(x => x.Id == id) ?? throw new KeyNotFoundException("Üye bulunamadı.");
    // Verilen günde geçerli, iptal edilmemiş bir üyelik var mı?
    internal bool HasMembershipOn(int memberId, DateOnly date) =>
        repository.GetMemberships(memberId).Any(x => x.CancelledOn is null && x.StartsOn <= date && x.EndsOn >= date);

    private Membership RequireMembership(int id) => repository.GetMemberships().FirstOrDefault(x => x.Id == id) ?? throw new KeyNotFoundException("Üyelik bulunamadı.");

    private IEnumerable<(int MemberId, MembershipInfoDto Info)> GetMembershipInfos(int? memberId = null)
    {
        var today = clock.Today;
        var plans = repository.GetPlans().ToDictionary(x => x.Id, x => x.Name);
        var paid = repository.GetPayments().GroupBy(x => x.MembershipId).ToDictionary(x => x.Key, x => x.Sum(p => p.Amount));
        return repository.GetMemberships(memberId).Select(x =>
        {
            var status = x.CancelledOn is not null ? "cancelled" : x.StartsOn > today ? "upcoming" : x.EndsOn < today ? "expired" : "active";
            var total = paid.GetValueOrDefault(x.Id);
            // İptal edilen üyelikten borç istenmez.
            var balance = x.CancelledOn is null ? x.Price - total : 0;
            var days = status == "active" ? x.EndsOn.DayNumber - today.DayNumber + 1 : 0;
            return (x.MemberId, new MembershipInfoDto(x.Id, x.PlanId, plans[x.PlanId], x.StartsOn, x.EndsOn, status, days, x.Price, total, balance));
        }).ToArray();
    }
    private static MemberDto ToDto(Member member, IReadOnlyList<MembershipInfoDto> memberships)
    {
        // Listede tek üyelik gösterilir: önce geçerli olan, yoksa sıradaki, yoksa en son biten.
        var shown = memberships.FirstOrDefault(x => x.Status == "active")
            ?? memberships.Where(x => x.Status == "upcoming").MinBy(x => x.StartsOn)
            ?? memberships.Where(x => x.Status == "expired").MaxBy(x => x.EndsOn);
        return new MemberDto(member.Id, member.Name, member.Phone, member.Email, member.JoinedOn, member.Notes, member.IsActive,
            shown?.Status ?? "none", memberships.Sum(x => x.Balance), shown);
    }
    private static void CheckMoney(decimal amount)
    {
        if (decimal.Round(amount, 2) != amount) throw new ValidationException("Tutar en fazla iki ondalık basamaklı olabilir.");
    }
    private static void CheckMethod(string method)
    {
        if (!Methods.Contains(method)) throw new ValidationException("Ödeme yöntemi Nakit, Kart veya Havale olmalıdır.");
    }
    private static string Digits(string phone) => string.Concat(phone.Where(char.IsAsciiDigit)).TrimStart('0');
}
