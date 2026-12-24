using Npgsql;
using StudioManagement.Models;

namespace StudioManagement.Repositories;

// Aynı işlemleri Supabase'deki PostgreSQL veritabanında yapar. Değerler her zaman parametreyle gönderilir.
public class PostgresGymRepository(NpgsqlDataSource dataSource) : IGymRepository
{
    private const string MemberColumns = "id, name, phone, email, joined_on, notes, is_active";
    private const string PlanColumns = "id, name, months, price, is_active";
    private const string TrainerColumns = "id, name, specialty, phone";
    private const string MembershipColumns = "id, member_id, plan_id, starts_on, ends_on, price, cancelled_on";
    private const string PaymentColumns = "id, membership_id, amount, paid_on, method";
    private const string SessionColumns = "id, session_date, starts_at, duration_minutes, class_type_id, room_id, trainer_id, capacity";

    // Eksik tablo veya yetki, ilk isteği beklemeden API açılırken anlaşılır.
    public void CheckConnection()
    {
        GetMembers(); GetPlans(); GetRooms(); GetTrainers(); GetClassTypes(); GetMemberships(); GetPayments();
        GetCheckIns(DateTime.UtcNow, DateTime.UtcNow); GetSession(0); GetBookings();
    }

    public IReadOnlyList<Member> GetMembers() => Query($"SELECT {MemberColumns} FROM gym.members ORDER BY id", ReadMember);
    public Member SaveMember(Member x) => One(x.Id == 0
        ? $"INSERT INTO gym.members (name, phone, email, joined_on, notes, is_active) VALUES (@name, @phone, @email, @joined, @notes, @active) RETURNING {MemberColumns}"
        : $"UPDATE gym.members SET name = @name, phone = @phone, email = @email, joined_on = @joined, notes = @notes, is_active = @active WHERE id = @id RETURNING {MemberColumns}",
        ReadMember, ("id", x.Id), ("name", x.Name), ("phone", x.Phone), ("email", x.Email), ("joined", x.JoinedOn), ("notes", x.Notes), ("active", x.IsActive));

    public IReadOnlyList<Plan> GetPlans() => Query($"SELECT {PlanColumns} FROM gym.plans ORDER BY id", ReadPlan);
    public Plan SavePlan(Plan x) => One(x.Id == 0
        ? $"INSERT INTO gym.plans (name, months, price, is_active) VALUES (@name, @months, @price, @active) RETURNING {PlanColumns}"
        : $"UPDATE gym.plans SET name = @name, months = @months, price = @price, is_active = @active WHERE id = @id RETURNING {PlanColumns}",
        ReadPlan, ("id", x.Id), ("name", x.Name), ("months", x.Months), ("price", x.Price), ("active", x.IsActive));

    public IReadOnlyList<Room> GetRooms() => Query("SELECT id, name, capacity FROM gym.rooms ORDER BY id", ReadRoom);
    public Room SaveRoom(Room x) => One(x.Id == 0
        ? "INSERT INTO gym.rooms (name, capacity) VALUES (@name, @capacity) RETURNING id, name, capacity"
        : "UPDATE gym.rooms SET name = @name, capacity = @capacity WHERE id = @id RETURNING id, name, capacity",
        ReadRoom, ("id", x.Id), ("name", x.Name), ("capacity", x.Capacity));
    public void DeleteRoom(int id) => Execute("DELETE FROM gym.rooms WHERE id = @id", ("id", id));

    public IReadOnlyList<Trainer> GetTrainers() => Query($"SELECT {TrainerColumns} FROM gym.trainers ORDER BY id", ReadTrainer);
    public Trainer SaveTrainer(Trainer x) => One(x.Id == 0
        ? $"INSERT INTO gym.trainers (name, specialty, phone) VALUES (@name, @specialty, @phone) RETURNING {TrainerColumns}"
        : $"UPDATE gym.trainers SET name = @name, specialty = @specialty, phone = @phone WHERE id = @id RETURNING {TrainerColumns}",
        ReadTrainer, ("id", x.Id), ("name", x.Name), ("specialty", x.Specialty), ("phone", x.Phone));
    public void DeleteTrainer(int id) => Execute("DELETE FROM gym.trainers WHERE id = @id", ("id", id));

    public IReadOnlyList<ClassType> GetClassTypes() => Query("SELECT id, name FROM gym.class_types ORDER BY id", ReadClassType);
    public ClassType SaveClassType(ClassType x) => One(x.Id == 0
        ? "INSERT INTO gym.class_types (name) VALUES (@name) RETURNING id, name"
        : "UPDATE gym.class_types SET name = @name WHERE id = @id RETURNING id, name",
        ReadClassType, ("id", x.Id), ("name", x.Name));
    public void DeleteClassType(int id) => Execute("DELETE FROM gym.class_types WHERE id = @id", ("id", id));

    public IReadOnlyList<Membership> GetMemberships(int? memberId = null) => memberId is null
        ? Query($"SELECT {MembershipColumns} FROM gym.memberships ORDER BY id", ReadMembership)
        : Query($"SELECT {MembershipColumns} FROM gym.memberships WHERE member_id = @member ORDER BY id", ReadMembership, ("member", memberId.Value));

    public Membership AddMembership(Membership x, Payment? firstPayment)
    {
        using var connection = dataSource.OpenConnection();
        using var transaction = connection.BeginTransaction();
        Membership saved;
        using (var insert = new NpgsqlCommand($"""
            INSERT INTO gym.memberships (member_id, plan_id, starts_on, ends_on, price)
            VALUES (@member, @plan, @starts, @ends, @price) RETURNING {MembershipColumns}
            """, connection, transaction))
        {
            AddParameters(insert, ("member", x.MemberId), ("plan", x.PlanId), ("starts", x.StartsOn), ("ends", x.EndsOn), ("price", x.Price));
            using var reader = insert.ExecuteReader();
            reader.Read();
            saved = ReadMembership(reader);
        }
        if (firstPayment is not null)
        {
            using var pay = new NpgsqlCommand("INSERT INTO gym.payments (membership_id, amount, paid_on, method) VALUES (@membership, @amount, @on, @method)", connection, transaction);
            AddParameters(pay, ("membership", saved.Id), ("amount", firstPayment.Amount), ("on", firstPayment.PaidOn), ("method", firstPayment.Method));
            pay.ExecuteNonQuery();
        }
        transaction.Commit();
        return saved;
    }
    public void CancelMembership(int id, DateOnly on) =>
        Execute("UPDATE gym.memberships SET cancelled_on = @on WHERE id = @id", ("on", on), ("id", id));

    public IReadOnlyList<Payment> GetPayments() => Query($"SELECT {PaymentColumns} FROM gym.payments ORDER BY id", ReadPayment);
    public Payment AddPayment(Payment x) => One($"INSERT INTO gym.payments (membership_id, amount, paid_on, method) VALUES (@membership, @amount, @on, @method) RETURNING {PaymentColumns}",
        ReadPayment, ("membership", x.MembershipId), ("amount", x.Amount), ("on", x.PaidOn), ("method", x.Method));

    public IReadOnlyList<CheckIn> GetCheckIns(DateTime fromUtc, DateTime toUtc, int? memberId = null)
    {
        const string sql = "SELECT id, member_id, checked_in_at FROM gym.check_ins WHERE checked_in_at >= @from AND checked_in_at < @to";
        return memberId is null
            ? Query(sql + " ORDER BY checked_in_at DESC", ReadCheckIn, ("from", fromUtc), ("to", toUtc))
            : Query(sql + " AND member_id = @member ORDER BY checked_in_at DESC", ReadCheckIn, ("from", fromUtc), ("to", toUtc), ("member", memberId.Value));
    }
    public CheckIn AddCheckIn(CheckIn x) => One("INSERT INTO gym.check_ins (member_id, checked_in_at) VALUES (@member, @at) RETURNING id, member_id, checked_in_at",
        ReadCheckIn, ("member", x.MemberId), ("at", x.At));
    public void DeleteCheckIn(int id) => Execute("DELETE FROM gym.check_ins WHERE id = @id", ("id", id));

    public IReadOnlyList<Session> GetSessions(DateOnly? from = null, DateOnly? to = null) => Query(
        $"SELECT {SessionColumns} FROM gym.sessions WHERE session_date BETWEEN @from AND @to ORDER BY session_date, starts_at, id",
        ReadSession, ("from", from ?? new DateOnly(2000, 1, 1)), ("to", to ?? new DateOnly(2999, 12, 31)));
    public Session? GetSession(int id) => Query($"SELECT {SessionColumns} FROM gym.sessions WHERE id = @id", ReadSession, ("id", id)).SingleOrDefault();
    public Session SaveSession(Session x) => One(x.Id == 0
        ? $"INSERT INTO gym.sessions (session_date, starts_at, duration_minutes, class_type_id, room_id, trainer_id, capacity) VALUES (@date, @time, @duration, @type, @room, @trainer, @capacity) RETURNING {SessionColumns}"
        : $"UPDATE gym.sessions SET session_date = @date, starts_at = @time, duration_minutes = @duration, class_type_id = @type, room_id = @room, trainer_id = @trainer, capacity = @capacity WHERE id = @id RETURNING {SessionColumns}",
        ReadSession, ("id", x.Id), ("date", x.Date), ("time", x.StartsAt), ("duration", x.DurationMinutes), ("type", x.ClassTypeId), ("room", x.RoomId), ("trainer", x.TrainerId), ("capacity", x.Capacity));
    // Dersin rezervasyonları, tablodaki ON DELETE CASCADE kuralıyla birlikte silinir.
    public void DeleteSession(int id) => Execute("DELETE FROM gym.sessions WHERE id = @id", ("id", id));

    public IReadOnlyList<Booking> GetBookings() => Query("SELECT session_id, member_id FROM gym.bookings ORDER BY created_at",
        row => new Booking(row.GetInt32(0), row.GetInt32(1)));
    public bool AddBooking(Booking x)
    {
        using var command = Command("""
            INSERT INTO gym.bookings (session_id, member_id)
            SELECT s.id, @member FROM gym.sessions s
            WHERE s.id = @session AND (SELECT count(*) FROM gym.bookings b WHERE b.session_id = s.id) < s.capacity
            """, ("session", x.SessionId), ("member", x.MemberId));
        return command.ExecuteNonQuery() == 1;
    }
    public void DeleteBooking(Booking x) => Execute("DELETE FROM gym.bookings WHERE session_id = @session AND member_id = @member",
        ("session", x.SessionId), ("member", x.MemberId));

    private List<T> Query<T>(string sql, Func<NpgsqlDataReader, T> map, params (string Name, object Value)[] parameters)
    {
        using var command = Command(sql, parameters);
        using var reader = command.ExecuteReader();
        var rows = new List<T>();
        while (reader.Read()) rows.Add(map(reader));
        return rows;
    }
    private T One<T>(string sql, Func<NpgsqlDataReader, T> map, params (string Name, object Value)[] parameters)
    {
        var rows = Query(sql, map, parameters);
        return rows.Count == 1 ? rows[0] : throw new KeyNotFoundException("Kayıt bulunamadı.");
    }
    private void Execute(string sql, params (string Name, object Value)[] parameters)
    {
        using var command = Command(sql, parameters);
        if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException("Kayıt bulunamadı.");
    }
    private NpgsqlCommand Command(string sql, params (string Name, object Value)[] parameters)
    {
        var command = dataSource.CreateCommand(sql);
        // Ekleme sorgusunda @id yoktur; kullanılmayan parametreyi göndermeyiz.
        AddParameters(command, parameters.Where(x => x.Name != "id" || sql.Contains("@id")).ToArray());
        return command;
    }
    private static void AddParameters(NpgsqlCommand command, params (string Name, object Value)[] parameters)
    {
        foreach (var (name, value) in parameters) command.Parameters.AddWithValue(name, value);
    }

    private static Member ReadMember(NpgsqlDataReader r) => new(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetFieldValue<DateOnly>(4), r.GetString(5), r.GetBoolean(6));
    private static Plan ReadPlan(NpgsqlDataReader r) => new(r.GetInt32(0), r.GetString(1), r.GetInt32(2), r.GetDecimal(3), r.GetBoolean(4));
    private static Room ReadRoom(NpgsqlDataReader r) => new(r.GetInt32(0), r.GetString(1), r.GetInt32(2));
    private static Trainer ReadTrainer(NpgsqlDataReader r) => new(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3));
    private static ClassType ReadClassType(NpgsqlDataReader r) => new(r.GetInt32(0), r.GetString(1));
    private static Membership ReadMembership(NpgsqlDataReader r) => new(r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetFieldValue<DateOnly>(3),
        r.GetFieldValue<DateOnly>(4), r.GetDecimal(5), r.IsDBNull(6) ? null : r.GetFieldValue<DateOnly>(6));
    private static Payment ReadPayment(NpgsqlDataReader r) => new(r.GetInt32(0), r.GetInt32(1), r.GetDecimal(2), r.GetFieldValue<DateOnly>(3), r.GetString(4));
    private static CheckIn ReadCheckIn(NpgsqlDataReader r) => new(r.GetInt32(0), r.GetInt32(1), r.GetDateTime(2));
    private static Session ReadSession(NpgsqlDataReader r) => new(r.GetInt32(0), r.GetFieldValue<DateOnly>(1), r.GetFieldValue<TimeOnly>(2),
        r.GetInt32(3), r.GetInt32(4), r.GetInt32(5), r.GetInt32(6), r.GetInt32(7));
}
