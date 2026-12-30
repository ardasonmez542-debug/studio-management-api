using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Sunum için kurgusal örnek kayıtlar. Tarihler çalıştırıldığı güne göre yerleşir.
// Formüllerdeki sayıların özel bir anlamı yoktur; kayıtlar doğal ve dağınık görünsün diye seçilmiştir.
public static class SampleData
{
    private static readonly string[] Names =
    [
        "Aylin Demir", "Mert Kaya", "Selin Aksoy", "Emre Yıldız", "Zeynep Arslan", "Burak Çelik", "Derya Koç", "Kerem Şahin",
        "Elif Güneş", "Onur Polat", "Ceren Uçar", "Tolga Aydın", "İrem Tunç", "Barış Özkan", "Melis Kurt", "Serkan Doğan",
        "Pınar Erdem", "Umut Kılıç", "Gizem Acar", "Hakan Taş", "Nazlı Bulut", "Cem Yalçın", "Buse Korkmaz", "Volkan Şen"
    ];

    private record SampleMember(int Id, DateOnly JoinedOn, DateOnly EndsOn)
    {
        public bool HasMembershipOn(DateOnly date) => JoinedOn <= date && EndsOn >= date;
    }

    private record Slot(int Hour, int Minute, int ClassType, int Room, int Trainer, int Duration, int Capacity);

    public static void Fill(IGymRepository repository, GymClock clock)
    {
        List<Plan> plans =
        [
            repository.SavePlan(new Plan(0, "Aylık", 1, 1500, true)),
            repository.SavePlan(new Plan(0, "3 Aylık", 3, 3900, true)),
            repository.SavePlan(new Plan(0, "6 Aylık", 6, 7200, true)),
            repository.SavePlan(new Plan(0, "Yıllık", 12, 12600, true))
        ];
        List<Room> rooms =
        [
            repository.SaveRoom(new Room(0, "Fonksiyonel Alan", 16)),
            repository.SaveRoom(new Room(0, "Stüdyo", 20)),
            repository.SaveRoom(new Room(0, "Spinning Salonu", 12))
        ];
        List<Trainer> trainers =
        [
            repository.SaveTrainer(new Trainer(0, "Ece Tan", "Fonksiyonel antrenman", "0555 000 01 01")),
            repository.SaveTrainer(new Trainer(0, "Deniz Er", "Yoga ve esneklik", "0555 000 01 02")),
            repository.SaveTrainer(new Trainer(0, "Can Özer", "Spinning ve kondisyon", "0555 000 01 03")),
            repository.SaveTrainer(new Trainer(0, "Ada Soylu", "Pilates", "0555 000 01 04"))
        ];
        List<ClassType> classTypes =
        [
            repository.SaveClassType(new ClassType(0, "HIIT")),
            repository.SaveClassType(new ClassType(0, "Yoga")),
            repository.SaveClassType(new ClassType(0, "Spinning")),
            repository.SaveClassType(new ClassType(0, "Pilates")),
            repository.SaveClassType(new ClassType(0, "Kuvvet"))
        ];

        var members = AddMembers(repository, clock.Today, plans);
        AddCheckIns(repository, clock, members);
        AddSessions(repository, clock.Today, members, rooms, trainers, classTypes);
    }

    private static List<SampleMember> AddMembers(IGymRepository repository, DateOnly today, List<Plan> plans)
    {
        var members = new List<SampleMember>();
        for (var i = 0; i < Names.Length; i++)
        {
            var joinedOn = today.AddDays(-(20 + i * 37 % 170));
            var phone = $"0555 000 02 {i + 1:00}";
            var email = $"uye{i + 1:00}@example.com";
            var member = repository.SaveMember(new Member(0, Names[i], phone, email, joinedOn, "", true));

            // Son üye henüz paket almamıştır.
            var isLast = i == Names.Length - 1;
            var endsOn = isLast ? today.AddDays(-1) : AddMemberships(repository, today, member, plans[i % 4], i);
            members.Add(new SampleMember(member.Id, joinedOn, endsOn));
        }
        return members;
    }

    // Üyeliği katıldığı günden bugüne kadar yeniler; son üyeliğin bitiş gününü döndürür.
    private static DateOnly AddMemberships(IGymRepository repository, DateOnly today, Member member, Plan plan, int i)
    {
        string[] methods = ["Kart", "Nakit", "Havale"];
        var neverRenews = i is 16 or 22;
        var startsOn = member.JoinedOn;
        while (true)
        {
            var endsOn = startsOn.AddMonths(plan.Months).AddDays(-1);
            var isCurrent = endsOn >= today;
            // Bazı güncel üyeliklerde ödemenin yarısı alınmıştır.
            var paid = isCurrent && i % 6 == 3 ? plan.Price / 2 : plan.Price;
            repository.AddMembership(
                new Membership(0, member.Id, plan.Id, startsOn, endsOn, plan.Price, null),
                new Payment(0, 0, paid, startsOn, methods[i % 3]));

            if (isCurrent || neverRenews) return endsOn;
            startsOn = endsOn.AddDays(1);
        }
    }

    // Son 7 günün girişleri.
    private static void AddCheckIns(IGymRepository repository, GymClock clock, List<SampleMember> members)
    {
        for (var day = -6; day <= 0; day++)
        {
            var date = clock.Today.AddDays(day);
            for (var i = 0; i < members.Count; i++)
            {
                var comesThatDay = (i * 5 + day * 3 + 30) % 7 <= 2;
                if (!comesThatDay || !members[i].HasMembershipOn(date)) continue;

                var at = clock.ToUtc(date, new TimeOnly(8 + i * 3 % 13, i * 17 % 60));
                // Bugün için gelecekteki bir saate giriş yazılmaz.
                if (at < DateTime.UtcNow) repository.AddCheckIn(new CheckIn(0, members[i].Id, at));
            }
        }
    }

    // Geçen haftanın ve önümüzdeki iki haftanın dersleri; yakın derslerde rezervasyon da vardır.
    private static void AddSessions(IGymRepository repository, DateOnly today, List<SampleMember> members,
        List<Room> rooms, List<Trainer> trainers, List<ClassType> classTypes)
    {
        // Sayılar, yukarıdaki listelerin sırasıdır: ClassType 1 = Yoga, Room 1 = Stüdyo, Trainer 1 = Deniz Er.
        Slot[] slots =
        [
            new Slot(9, 0, ClassType: 1, Room: 1, Trainer: 1, Duration: 60, Capacity: 14),
            new Slot(12, 30, ClassType: 0, Room: 0, Trainer: 0, Duration: 45, Capacity: 14),
            new Slot(18, 0, ClassType: 2, Room: 2, Trainer: 2, Duration: 45, Capacity: 12),
            new Slot(19, 0, ClassType: 3, Room: 1, Trainer: 3, Duration: 50, Capacity: 14),
            new Slot(20, 0, ClassType: 4, Room: 0, Trainer: 0, Duration: 60, Capacity: 14)
        ];
        for (var day = -6; day <= 13; day++)
        {
            var date = today.AddDays(day);
            for (var i = 0; i < slots.Length; i++)
            {
                var isSkipped = (day + 6 + i) % 4 == 3;
                if (isSkipped) continue;

                var slot = slots[i];
                var session = repository.SaveSession(new Session(0, date, new TimeOnly(slot.Hour, slot.Minute), slot.Duration,
                    classTypes[slot.ClassType].Id, rooms[slot.Room].Id, trainers[slot.Trainer].Id, slot.Capacity));

                var bookingCount = day > 3 ? 0 : 4 + (day + 6 + i * 3) % 9;
                var attendees = members.Where(member => member.HasMembershipOn(date)).Skip(i * 2).Take(bookingCount);
                foreach (var member in attendees) repository.AddBooking(new Booking(session.Id, member.Id));
            }
        }
    }
}
