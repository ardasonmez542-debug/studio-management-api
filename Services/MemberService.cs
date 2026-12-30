using System.ComponentModel.DataAnnotations;
using System.Globalization;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Üyeler ve üyelik durumları. Durum veritabanında saklanmaz; tarihlerden her seferinde hesaplanır.
public class MemberService(IGymRepository repository, GymClock clock)
{
    private static readonly StringComparer TurkishOrder = StringComparer.Create(new CultureInfo("tr-TR"), ignoreCase: true);

    public List<MemberDto> GetMembers()
    {
        var memberships = CalculateMemberships().ToLookup(membership => membership.MemberId);
        return repository.GetMembers()
            .Select(member => ToDto(member, memberships[member.Id].ToList()))
            .OrderBy(member => member.Name, TurkishOrder)
            .ToList();
    }

    public MemberDto GetMember(int id)
    {
        return ToDto(Require(id), CalculateMemberships(id));
    }

    // Üyenin bütün üyelikleri, en yeni önce.
    public List<MembershipInfoDto> GetMemberships(int memberId)
    {
        return CalculateMemberships(memberId)
            .OrderByDescending(membership => membership.StartsOn)
            .ToList();
    }

    public MemberDto Create(MemberRequest request)
    {
        var newMember = new Member(0, "", "", "", clock.Today, "", true);
        return Save(newMember, request);
    }

    public MemberDto Update(int id, MemberRequest request)
    {
        return Save(Require(id), request);
    }

    public MemberDto SetActive(int id, bool active)
    {
        repository.SaveMember(Require(id) with { IsActive = active });
        return GetMember(id);
    }

    // Üyeyi bulur; yoksa 404 döner.
    public Member Require(int id)
    {
        return repository.GetMembers().FirstOrDefault(member => member.Id == id)
            ?? throw new KeyNotFoundException("Üye bulunamadı.");
    }

    // Verilen günde geçerli, iptal edilmemiş bir üyelik var mı?
    public bool HasMembershipOn(int memberId, DateOnly date)
    {
        return repository.GetMemberships(memberId).Any(membership =>
            membership.CancelledOn is null && membership.StartsOn <= date && membership.EndsOn >= date);
    }

    private MemberDto Save(Member member, MemberRequest request)
    {
        var name = request.Name.Trim();
        if (name.Length < 2) throw new ValidationException("Ad soyad en az 2 karakter olmalıdır.");

        var phone = request.Phone?.Trim() ?? "";
        CheckPhoneIsUnique(phone, member.Id);

        var saved = repository.SaveMember(member with
        {
            Name = name,
            Phone = phone,
            Email = request.Email?.Trim() ?? "",
            Notes = request.Notes?.Trim() ?? ""
        });
        return GetMember(saved.Id);
    }

    // Aynı telefon iki üyede olursa resepsiyonda yanlış kişi seçilebilir.
    private void CheckPhoneIsUnique(string phone, int memberId)
    {
        var digits = OnlyDigits(phone);
        if (digits == "") return;

        var other = repository.GetMembers().FirstOrDefault(member => member.Id != memberId && OnlyDigits(member.Phone) == digits);
        if (other is not null) throw new ConflictException($"Bu telefon {other.Name} adlı üyede kayıtlı.");
    }

    // "0555 111" ile "555111" aynı telefon sayılır.
    private static string OnlyDigits(string phone)
    {
        return string.Concat(phone.Where(char.IsAsciiDigit)).TrimStart('0');
    }

    // Üyeliklerin durumunu, ödenen tutarını ve kalan borcunu hesaplar.
    private List<MembershipInfoDto> CalculateMemberships(int? memberId = null)
    {
        var planNames = repository.GetPlans().ToDictionary(plan => plan.Id, plan => plan.Name);
        var payments = repository.GetPayments().ToLookup(payment => payment.MembershipId);

        var result = new List<MembershipInfoDto>();
        foreach (var membership in repository.GetMemberships(memberId))
        {
            var status = GetStatus(membership);
            var daysLeft = status == "active" ? membership.EndsOn.DayNumber - clock.Today.DayNumber + 1 : 0;
            var paid = payments[membership.Id].Sum(payment => payment.Amount);
            // İptal edilen üyelikten borç istenmez.
            var balance = status == "cancelled" ? 0 : membership.Price - paid;

            result.Add(new MembershipInfoDto(
                membership.Id,
                membership.MemberId,
                membership.PlanId,
                planNames[membership.PlanId],
                membership.StartsOn,
                membership.EndsOn,
                status,
                daysLeft,
                membership.Price,
                paid,
                balance));
        }
        return result;
    }

    private string GetStatus(Membership membership)
    {
        if (membership.CancelledOn is not null) return "cancelled";
        if (membership.StartsOn > clock.Today) return "upcoming";
        if (membership.EndsOn < clock.Today) return "expired";
        return "active";
    }

    private static MemberDto ToDto(Member member, List<MembershipInfoDto> memberships)
    {
        // Listede tek üyelik gösterilir: önce geçerli olan, yoksa sıradaki, yoksa en son biten.
        var shown = memberships.FirstOrDefault(membership => membership.Status == "active")
            ?? memberships.Where(membership => membership.Status == "upcoming").MinBy(membership => membership.StartsOn)
            ?? memberships.Where(membership => membership.Status == "expired").MaxBy(membership => membership.EndsOn);

        return new MemberDto(
            member.Id,
            member.Name,
            member.Phone,
            member.Email,
            member.JoinedOn,
            member.Notes,
            member.IsActive,
            shown?.Status ?? "none",
            memberships.Sum(membership => membership.Balance),
            shown);
    }
}
