using System.ComponentModel.DataAnnotations;
using System.Globalization;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Ders programı ve rezervasyonlar. Salon ile eğitmen çakışmalarını ve kontenjanı denetler.
public class SessionService(IGymRepository repository, MemberService members, GymClock clock)
{
    public IReadOnlyList<SessionDto> GetSessions(DateOnly from, DateOnly to)
    {
        if (to < from || to.DayNumber - from.DayNumber > 62) throw new ValidationException("Tarih aralığı 0-62 gün olmalıdır.");
        return ToDtos(repository.GetSessions(from, to));
    }
    public SessionDto GetSession(int id) => ToDtos([Require(id)])[0];

    public SessionDto Save(int id, SessionRequest request)
    {
        if (id != 0) Require(id);
        var date = request.Date!.Value;
        if (date < clock.Today.AddYears(-1) || date > clock.Today.AddYears(1)) throw new ValidationException("Ders tarihi bugünden en fazla bir yıl uzakta olabilir.");
        var time = TimeOnly.ParseExact(request.Time, "HH:mm", CultureInfo.InvariantCulture);
        var start = Minutes(time);
        var end = start + request.DurationMinutes;
        if (end >= 24 * 60) throw new ValidationException("Ders aynı gün içinde bitmelidir.");
        var room = repository.GetRooms().FirstOrDefault(x => x.Id == request.RoomId) ?? throw new ValidationException("Seçilen salon mevcut değil.");
        if (repository.GetTrainers().All(x => x.Id != request.TrainerId)) throw new ValidationException("Seçilen eğitmen mevcut değil.");
        if (repository.GetClassTypes().All(x => x.Id != request.ClassTypeId)) throw new ValidationException("Seçilen ders türü mevcut değil.");
        if (request.Capacity > room.Capacity) throw new ValidationException($"Kontenjan, {room.Name} kapasitesini ({room.Capacity}) aşamaz.");
        var booked = id == 0 ? 0 : repository.GetBookings().Count(x => x.SessionId == id);
        if (request.Capacity < booked) throw new ConflictException($"Derste {booked} rezervasyon var; kontenjan bunun altına inemez.");

        foreach (var other in repository.GetSessions(date, date).Where(x => x.Id != id))
        {
            if (Minutes(other.StartsAt) >= end || start >= Minutes(other.StartsAt) + other.DurationMinutes) continue;
            if (other.RoomId == request.RoomId) throw new ConflictException($"{room.Name} bu saatte dolu ({other.StartsAt:HH:mm} dersi).");
            if (other.TrainerId == request.TrainerId) throw new ConflictException($"Eğitmenin bu saatte başka dersi var ({other.StartsAt:HH:mm}).");
        }
        return GetSession(repository.SaveSession(new Session(id, date, time, request.DurationMinutes,
            request.ClassTypeId, request.RoomId, request.TrainerId, request.Capacity)).Id);
    }
    public void Delete(int id) => repository.DeleteSession(id);

    public IReadOnlyList<PersonDto> GetAttendees(int sessionId)
    {
        Require(sessionId);
        var names = repository.GetMembers().ToDictionary(x => x.Id, x => x.Name);
        return repository.GetBookings().Where(x => x.SessionId == sessionId).Select(x => new PersonDto(x.MemberId, names[x.MemberId])).ToArray();
    }
    public IReadOnlyList<PersonDto> Book(int sessionId, int memberId)
    {
        var session = Require(sessionId);
        var member = members.Require(memberId);
        if (session.Date < clock.Today) throw new ConflictException("Geçmiş derse rezervasyon yapılamaz.");
        if (!member.IsActive) throw new ConflictException("Arşivdeki üyeye rezervasyon yapılamaz.");
        if (!members.HasMembershipOn(memberId, session.Date)) throw new ConflictException($"{member.Name} adlı üyenin ders gününde geçerli üyeliği yok.");
        var booking = new Booking(sessionId, memberId);
        if (repository.GetBookings().Contains(booking)) throw new ConflictException($"{member.Name} bu derse zaten kayıtlı.");
        if (!repository.AddBooking(booking)) throw new ConflictException("Ders dolu.");
        return GetAttendees(sessionId);
    }
    public IReadOnlyList<PersonDto> CancelBooking(int sessionId, int memberId)
    {
        repository.DeleteBooking(new Booking(sessionId, memberId));
        return GetAttendees(sessionId);
    }
    internal IReadOnlyList<SessionDto> GetUpcomingFor(int memberId)
    {
        var ids = repository.GetBookings().Where(x => x.MemberId == memberId).Select(x => x.SessionId).ToHashSet();
        return ToDtos(repository.GetSessions(clock.Today).Where(x => ids.Contains(x.Id)).ToArray());
    }

    private Session Require(int id) => repository.GetSession(id) ?? throw new KeyNotFoundException("Ders bulunamadı.");
    private static int Minutes(TimeOnly time) => time.Hour * 60 + time.Minute;
    private SessionDto[] ToDtos(IReadOnlyList<Session> sessions)
    {
        var rooms = repository.GetRooms().ToDictionary(x => x.Id, x => x.Name);
        var trainers = repository.GetTrainers().ToDictionary(x => x.Id, x => x.Name);
        var types = repository.GetClassTypes().ToDictionary(x => x.Id, x => x.Name);
        var booked = repository.GetBookings().CountBy(x => x.SessionId).ToDictionary();
        return sessions.Select(x => new SessionDto(x.Id, x.Date, x.StartsAt.ToString("HH:mm", CultureInfo.InvariantCulture),
            x.StartsAt.AddMinutes(x.DurationMinutes).ToString("HH:mm", CultureInfo.InvariantCulture), x.DurationMinutes,
            x.ClassTypeId, types[x.ClassTypeId], x.RoomId, rooms[x.RoomId], x.TrainerId, trainers[x.TrainerId],
            x.Capacity, booked.GetValueOrDefault(x.Id))).ToArray();
    }
}
