using System.Data;
using Npgsql;
using StudioManagement.Models;

namespace StudioManagement.Repositories;

// Aynı işlemleri Supabase'deki PostgreSQL veritabanında yapar. Tablolar: database/supabase.sql
public class PostgresGymRepository(Database database) : IGymRepository
{
    // Eksik tablo veya yetki, ilk isteği beklemeden API açılırken anlaşılır.
    public void CheckConnection()
    {
        GetMembers();
        GetPlans();
        GetRooms();
        GetTrainers();
        GetClassTypes();
        GetMemberships();
        GetPayments();
        GetCheckIns(DateTime.UtcNow, DateTime.UtcNow);
        GetSession(0);
        GetBookings();
    }

    // ---- Üyeler ----
    public List<Member> GetMembers()
    {
        return database.Query("SELECT * FROM gym.members ORDER BY id", ReadMember);
    }

    public Member SaveMember(Member member)
    {
        const string insert = """
            INSERT INTO gym.members (name, phone, email, joined_on, notes, is_active)
            VALUES (@name, @phone, @email, @joined_on, @notes, @is_active)
            RETURNING *
            """;
        const string update = """
            UPDATE gym.members
            SET name = @name, phone = @phone, email = @email, joined_on = @joined_on, notes = @notes, is_active = @is_active
            WHERE id = @id
            RETURNING *
            """;
        return database.QueryOne(member.Id == 0 ? insert : update, ReadMember,
            ("id", member.Id),
            ("name", member.Name),
            ("phone", member.Phone),
            ("email", member.Email),
            ("joined_on", member.JoinedOn),
            ("notes", member.Notes),
            ("is_active", member.IsActive));
    }

    private static Member ReadMember(NpgsqlDataReader row) => new(
        row.GetInt32("id"),
        row.GetString("name"),
        row.GetString("phone"),
        row.GetString("email"),
        row.GetFieldValue<DateOnly>("joined_on"),
        row.GetString("notes"),
        row.GetBoolean("is_active"));

    // ---- Paketler ----
    public List<Plan> GetPlans()
    {
        return database.Query("SELECT * FROM gym.plans ORDER BY id", ReadPlan);
    }

    public Plan SavePlan(Plan plan)
    {
        const string insert = """
            INSERT INTO gym.plans (name, months, price, is_active)
            VALUES (@name, @months, @price, @is_active)
            RETURNING *
            """;
        const string update = """
            UPDATE gym.plans
            SET name = @name, months = @months, price = @price, is_active = @is_active
            WHERE id = @id
            RETURNING *
            """;
        return database.QueryOne(plan.Id == 0 ? insert : update, ReadPlan,
            ("id", plan.Id),
            ("name", plan.Name),
            ("months", plan.Months),
            ("price", plan.Price),
            ("is_active", plan.IsActive));
    }

    private static Plan ReadPlan(NpgsqlDataReader row) => new(
        row.GetInt32("id"),
        row.GetString("name"),
        row.GetInt32("months"),
        row.GetDecimal("price"),
        row.GetBoolean("is_active"));

    // ---- Salonlar ----
    public List<Room> GetRooms()
    {
        return database.Query("SELECT * FROM gym.rooms ORDER BY id", ReadRoom);
    }

    public Room SaveRoom(Room room)
    {
        const string insert = "INSERT INTO gym.rooms (name, capacity) VALUES (@name, @capacity) RETURNING *";
        const string update = "UPDATE gym.rooms SET name = @name, capacity = @capacity WHERE id = @id RETURNING *";
        return database.QueryOne(room.Id == 0 ? insert : update, ReadRoom,
            ("id", room.Id),
            ("name", room.Name),
            ("capacity", room.Capacity));
    }

    public void DeleteRoom(int id) => Delete("DELETE FROM gym.rooms WHERE id = @id", ("id", id));

    private static Room ReadRoom(NpgsqlDataReader row) => new(
        row.GetInt32("id"),
        row.GetString("name"),
        row.GetInt32("capacity"));

    // ---- Eğitmenler ----
    public List<Trainer> GetTrainers()
    {
        return database.Query("SELECT * FROM gym.trainers ORDER BY id", ReadTrainer);
    }

    public Trainer SaveTrainer(Trainer trainer)
    {
        const string insert = """
            INSERT INTO gym.trainers (name, specialty, phone)
            VALUES (@name, @specialty, @phone)
            RETURNING *
            """;
        const string update = """
            UPDATE gym.trainers
            SET name = @name, specialty = @specialty, phone = @phone
            WHERE id = @id
            RETURNING *
            """;
        return database.QueryOne(trainer.Id == 0 ? insert : update, ReadTrainer,
            ("id", trainer.Id),
            ("name", trainer.Name),
            ("specialty", trainer.Specialty),
            ("phone", trainer.Phone));
    }

    public void DeleteTrainer(int id) => Delete("DELETE FROM gym.trainers WHERE id = @id", ("id", id));

    private static Trainer ReadTrainer(NpgsqlDataReader row) => new(
        row.GetInt32("id"),
        row.GetString("name"),
        row.GetString("specialty"),
        row.GetString("phone"));

    // ---- Ders türleri ----
    public List<ClassType> GetClassTypes()
    {
        return database.Query("SELECT * FROM gym.class_types ORDER BY id", ReadClassType);
    }

    public ClassType SaveClassType(ClassType classType)
    {
        const string insert = "INSERT INTO gym.class_types (name) VALUES (@name) RETURNING *";
        const string update = "UPDATE gym.class_types SET name = @name WHERE id = @id RETURNING *";
        return database.QueryOne(classType.Id == 0 ? insert : update, ReadClassType,
            ("id", classType.Id),
            ("name", classType.Name));
    }

    public void DeleteClassType(int id) => Delete("DELETE FROM gym.class_types WHERE id = @id", ("id", id));

    private static ClassType ReadClassType(NpgsqlDataReader row) => new(row.GetInt32("id"), row.GetString("name"));

    // ---- Üyelikler ----
    public List<Membership> GetMemberships(int? memberId = null)
    {
        if (memberId is null)
            return database.Query("SELECT * FROM gym.memberships ORDER BY id", ReadMembership);

        return database.Query("SELECT * FROM gym.memberships WHERE member_id = @member_id ORDER BY id", ReadMembership,
            ("member_id", memberId.Value));
    }

    // Üyelik ve ilk ödeme tek transaction içindedir: Commit'e gelmeden hata olursa ikisi de kaydedilmez.
    public Membership AddMembership(Membership membership, Payment? firstPayment)
    {
        const string insertMembership = """
            INSERT INTO gym.memberships (member_id, plan_id, starts_on, ends_on, price)
            VALUES (@member_id, @plan_id, @starts_on, @ends_on, @price)
            RETURNING *
            """;
        using var connection = database.Open();
        using var transaction = connection.BeginTransaction();

        Membership saved;
        using (var command = Database.CreateCommand(connection, insertMembership,
            ("member_id", membership.MemberId),
            ("plan_id", membership.PlanId),
            ("starts_on", membership.StartsOn),
            ("ends_on", membership.EndsOn),
            ("price", membership.Price)))
        using (var reader = command.ExecuteReader())
        {
            reader.Read();
            saved = ReadMembership(reader);
        }

        if (firstPayment is not null)
        {
            var payment = firstPayment with { MembershipId = saved.Id };
            using var command = Database.CreateCommand(connection, InsertPayment, PaymentValues(payment));
            command.ExecuteNonQuery();
        }

        transaction.Commit();
        return saved;
    }

    public void CancelMembership(int id, DateOnly on)
    {
        database.Execute("UPDATE gym.memberships SET cancelled_on = @cancelled_on WHERE id = @id",
            ("cancelled_on", on),
            ("id", id));
    }

    private static Membership ReadMembership(NpgsqlDataReader row) => new(
        row.GetInt32("id"),
        row.GetInt32("member_id"),
        row.GetInt32("plan_id"),
        row.GetFieldValue<DateOnly>("starts_on"),
        row.GetFieldValue<DateOnly>("ends_on"),
        row.GetDecimal("price"),
        row.IsDBNull("cancelled_on") ? null : row.GetFieldValue<DateOnly>("cancelled_on"));

    // ---- Ödemeler ----
    private const string InsertPayment = """
        INSERT INTO gym.payments (membership_id, amount, paid_on, method)
        VALUES (@membership_id, @amount, @paid_on, @method)
        RETURNING *
        """;

    public List<Payment> GetPayments()
    {
        return database.Query("SELECT * FROM gym.payments ORDER BY id", ReadPayment);
    }

    public Payment AddPayment(Payment payment)
    {
        return database.QueryOne(InsertPayment, ReadPayment, PaymentValues(payment));
    }

    private static (string Name, object Value)[] PaymentValues(Payment payment) =>
    [
        ("membership_id", payment.MembershipId),
        ("amount", payment.Amount),
        ("paid_on", payment.PaidOn),
        ("method", payment.Method)
    ];

    private static Payment ReadPayment(NpgsqlDataReader row) => new(
        row.GetInt32("id"),
        row.GetInt32("membership_id"),
        row.GetDecimal("amount"),
        row.GetFieldValue<DateOnly>("paid_on"),
        row.GetString("method"));

    // ---- Girişler ----
    public List<CheckIn> GetCheckIns(DateTime fromUtc, DateTime toUtc, int? memberId = null)
    {
        var memberFilter = memberId is null ? "" : "AND member_id = @member_id";
        var sql = $"""
            SELECT * FROM gym.check_ins
            WHERE checked_in_at >= @from AND checked_in_at < @to {memberFilter}
            ORDER BY checked_in_at DESC
            """;
        return database.Query(sql, ReadCheckIn,
            ("from", fromUtc),
            ("to", toUtc),
            ("member_id", memberId ?? 0));
    }

    public CheckIn AddCheckIn(CheckIn checkIn)
    {
        const string insert = """
            INSERT INTO gym.check_ins (member_id, checked_in_at)
            VALUES (@member_id, @checked_in_at)
            RETURNING *
            """;
        return database.QueryOne(insert, ReadCheckIn,
            ("member_id", checkIn.MemberId),
            ("checked_in_at", checkIn.At));
    }

    public void DeleteCheckIn(int id) => Delete("DELETE FROM gym.check_ins WHERE id = @id", ("id", id));

    private static CheckIn ReadCheckIn(NpgsqlDataReader row) => new(
        row.GetInt32("id"),
        row.GetInt32("member_id"),
        row.GetDateTime("checked_in_at"));

    // ---- Dersler ----
    public List<Session> GetSessions(DateOnly? from = null, DateOnly? to = null)
    {
        const string sql = """
            SELECT * FROM gym.sessions
            WHERE session_date BETWEEN @from AND @to
            ORDER BY session_date, starts_at, id
            """;
        return database.Query(sql, ReadSession,
            ("from", from ?? new DateOnly(2000, 1, 1)),
            ("to", to ?? new DateOnly(2999, 12, 31)));
    }

    public Session? GetSession(int id)
    {
        return database.Query("SELECT * FROM gym.sessions WHERE id = @id", ReadSession, ("id", id)).SingleOrDefault();
    }

    public Session SaveSession(Session session)
    {
        const string insert = """
            INSERT INTO gym.sessions (session_date, starts_at, duration_minutes, class_type_id, room_id, trainer_id, capacity)
            VALUES (@session_date, @starts_at, @duration_minutes, @class_type_id, @room_id, @trainer_id, @capacity)
            RETURNING *
            """;
        const string update = """
            UPDATE gym.sessions
            SET session_date = @session_date, starts_at = @starts_at, duration_minutes = @duration_minutes,
                class_type_id = @class_type_id, room_id = @room_id, trainer_id = @trainer_id, capacity = @capacity
            WHERE id = @id
            RETURNING *
            """;
        return database.QueryOne(session.Id == 0 ? insert : update, ReadSession,
            ("id", session.Id),
            ("session_date", session.Date),
            ("starts_at", session.StartsAt),
            ("duration_minutes", session.DurationMinutes),
            ("class_type_id", session.ClassTypeId),
            ("room_id", session.RoomId),
            ("trainer_id", session.TrainerId),
            ("capacity", session.Capacity));
    }

    // Dersin rezervasyonları, tablodaki ON DELETE CASCADE kuralıyla birlikte silinir.
    public void DeleteSession(int id) => Delete("DELETE FROM gym.sessions WHERE id = @id", ("id", id));

    private static Session ReadSession(NpgsqlDataReader row) => new(
        row.GetInt32("id"),
        row.GetFieldValue<DateOnly>("session_date"),
        row.GetFieldValue<TimeOnly>("starts_at"),
        row.GetInt32("duration_minutes"),
        row.GetInt32("class_type_id"),
        row.GetInt32("room_id"),
        row.GetInt32("trainer_id"),
        row.GetInt32("capacity"));

    // ---- Rezervasyonlar ----
    public List<Booking> GetBookings()
    {
        return database.Query("SELECT * FROM gym.bookings ORDER BY created_at", ReadBooking);
    }

    // Yalnızca boş yer varsa ekler; ders doluysa hiçbir satır eklenmez ve false döner.
    public bool AddBooking(Booking booking)
    {
        const string sql = """
            INSERT INTO gym.bookings (session_id, member_id)
            SELECT s.id, @member_id
            FROM gym.sessions s
            WHERE s.id = @session_id
              AND (SELECT count(*) FROM gym.bookings b WHERE b.session_id = s.id) < s.capacity
            """;
        var added = database.Execute(sql,
            ("session_id", booking.SessionId),
            ("member_id", booking.MemberId));
        return added == 1;
    }

    public void DeleteBooking(Booking booking)
    {
        Delete("DELETE FROM gym.bookings WHERE session_id = @session_id AND member_id = @member_id",
            ("session_id", booking.SessionId),
            ("member_id", booking.MemberId));
    }

    private static Booking ReadBooking(NpgsqlDataReader row) => new(row.GetInt32("session_id"), row.GetInt32("member_id"));

    // Silinecek kayıt yoksa 404 döner.
    private void Delete(string sql, params (string Name, object Value)[] parameters)
    {
        var deleted = database.Execute(sql, parameters);
        if (deleted == 0) throw new KeyNotFoundException("Kayıt bulunamadı.");
    }
}
