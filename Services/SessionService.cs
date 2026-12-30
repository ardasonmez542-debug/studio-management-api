using System.ComponentModel.DataAnnotations;
using System.Globalization;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Ders programı ve rezervasyonlar. Salon ile eğitmen çakışmalarını ve kontenjanı denetler.
public class SessionService(IGymRepository repository, MemberService members, GymClock clock)
{
    // ---- Dersler ----
    public List<SessionDto> GetSessions(DateOnly from, DateOnly to)
    {
        var days = to.DayNumber - from.DayNumber;
        if (days < 0 || days > 62) throw new ValidationException("Tarih aralığı 0-62 gün olmalıdır.");
        return ToDtos(repository.GetSessions(from, to));
    }

    public SessionDto GetSession(int id)
    {
        return ToDtos([Require(id)]).Single();
    }

    // Üyenin bugünden sonraki rezervasyonları.
    public List<SessionDto> GetUpcomingForMember(int memberId)
    {
        var sessionIds = repository.GetBookings()
            .Where(booking => booking.MemberId == memberId)
            .Select(booking => booking.SessionId)
            .ToHashSet();
        var upcoming = repository.GetSessions(from: clock.Today)
            .Where(session => sessionIds.Contains(session.Id))
            .ToList();
        return ToDtos(upcoming);
    }

    public SessionDto Create(SessionRequest request)
    {
        return Save(0, request);
    }

    public SessionDto Update(int id, SessionRequest request)
    {
        Require(id);
        return Save(id, request);
    }

    public void Delete(int id)
    {
        repository.DeleteSession(id);
    }

    private SessionDto Save(int id, SessionRequest request)
    {
        var session = new Session(
            id,
            request.Date!.Value,
            TimeOnly.ParseExact(request.Time, "HH:mm", CultureInfo.InvariantCulture),
            request.DurationMinutes,
            request.ClassTypeId,
            request.RoomId,
            request.TrainerId,
            request.Capacity);

        CheckDateAndTime(session);
        var room = CheckSelections(session);
        CheckCapacity(session, room);
        CheckNoConflict(session, room);

        var saved = repository.SaveSession(session);
        return GetSession(saved.Id);
    }

    // ---- Ders kaydedilmeden önceki denetimler ----
    private void CheckDateAndTime(Session session)
    {
        if (session.Date < clock.Today.AddYears(-1) || session.Date > clock.Today.AddYears(1))
            throw new ValidationException("Ders tarihi bugünden en fazla bir yıl uzakta olabilir.");
        if (EndMinute(session) >= 24 * 60)
            throw new ValidationException("Ders aynı gün içinde bitmelidir.");
    }

    private Room CheckSelections(Session session)
    {
        var room = repository.GetRooms().FirstOrDefault(room => room.Id == session.RoomId);
        if (room is null)
            throw new ValidationException("Seçilen salon mevcut değil.");
        if (!repository.GetTrainers().Any(trainer => trainer.Id == session.TrainerId))
            throw new ValidationException("Seçilen eğitmen mevcut değil.");
        if (!repository.GetClassTypes().Any(classType => classType.Id == session.ClassTypeId))
            throw new ValidationException("Seçilen ders türü mevcut değil.");
        return room;
    }

    private void CheckCapacity(Session session, Room room)
    {
        if (session.Capacity > room.Capacity)
            throw new ValidationException($"Kontenjan, {room.Name} kapasitesini ({room.Capacity}) aşamaz.");
        if (session.Id == 0) return;

        var booked = repository.GetBookings().Count(booking => booking.SessionId == session.Id);
        if (session.Capacity < booked)
            throw new ConflictException($"Derste {booked} rezervasyon var; kontenjan bunun altına inemez.");
    }

    // Aynı salon veya aynı eğitmen, saatleri kesişen iki derste olamaz.
    private void CheckNoConflict(Session session, Room room)
    {
        foreach (var other in repository.GetSessions(session.Date, session.Date))
        {
            if (other.Id == session.Id) continue;

            var overlaps = StartMinute(session) < EndMinute(other) && StartMinute(other) < EndMinute(session);
            if (!overlaps) continue;

            if (other.RoomId == session.RoomId)
                throw new ConflictException($"{room.Name} bu saatte dolu ({other.StartsAt:HH:mm} dersi).");
            if (other.TrainerId == session.TrainerId)
                throw new ConflictException($"Eğitmenin bu saatte başka dersi var ({other.StartsAt:HH:mm}).");
        }
    }

    // Günün kaçıncı dakikası? 10:30 -> 630
    private static int StartMinute(Session session) => session.StartsAt.Hour * 60 + session.StartsAt.Minute;
    private static int EndMinute(Session session) => StartMinute(session) + session.DurationMinutes;

    // ---- Rezervasyonlar ----
    public List<PersonDto> GetAttendees(int sessionId)
    {
        Require(sessionId);
        var names = repository.GetMembers().ToDictionary(member => member.Id, member => member.Name);
        return repository.GetBookings()
            .Where(booking => booking.SessionId == sessionId)
            .Select(booking => new PersonDto(booking.MemberId, names[booking.MemberId]))
            .ToList();
    }

    public List<PersonDto> Book(int sessionId, int memberId)
    {
        var session = Require(sessionId);
        var member = members.Require(memberId);
        var booking = new Booking(sessionId, memberId);

        if (session.Date < clock.Today)
            throw new ConflictException("Geçmiş derse rezervasyon yapılamaz.");
        if (!member.IsActive)
            throw new ConflictException("Arşivdeki üyeye rezervasyon yapılamaz.");
        if (!members.HasMembershipOn(memberId, session.Date))
            throw new ConflictException($"{member.Name} adlı üyenin ders gününde geçerli üyeliği yok.");
        if (repository.GetBookings().Contains(booking))
            throw new ConflictException($"{member.Name} bu derse zaten kayıtlı.");
        if (!repository.AddBooking(booking))
            throw new ConflictException("Ders dolu.");

        return GetAttendees(sessionId);
    }

    public List<PersonDto> CancelBooking(int sessionId, int memberId)
    {
        repository.DeleteBooking(new Booking(sessionId, memberId));
        return GetAttendees(sessionId);
    }

    // Dersi bulur; yoksa 404 döner.
    private Session Require(int id)
    {
        return repository.GetSession(id) ?? throw new KeyNotFoundException("Ders bulunamadı.");
    }

    // Derslere salon, eğitmen, ders türü adlarını ve rezervasyon sayısını ekler.
    private List<SessionDto> ToDtos(List<Session> sessions)
    {
        var roomNames = repository.GetRooms().ToDictionary(room => room.Id, room => room.Name);
        var trainerNames = repository.GetTrainers().ToDictionary(trainer => trainer.Id, trainer => trainer.Name);
        var classTypeNames = repository.GetClassTypes().ToDictionary(classType => classType.Id, classType => classType.Name);
        var bookings = repository.GetBookings().ToLookup(booking => booking.SessionId);

        var result = new List<SessionDto>();
        foreach (var session in sessions)
        {
            result.Add(new SessionDto(
                session.Id,
                session.Date,
                FormatTime(session.StartsAt),
                FormatTime(session.StartsAt.AddMinutes(session.DurationMinutes)),
                session.DurationMinutes,
                session.ClassTypeId,
                classTypeNames[session.ClassTypeId],
                session.RoomId,
                roomNames[session.RoomId],
                session.TrainerId,
                trainerNames[session.TrainerId],
                session.Capacity,
                bookings[session.Id].Count()));
        }
        return result;
    }

    private static string FormatTime(TimeOnly time) => time.ToString("HH:mm", CultureInfo.InvariantCulture);
}
