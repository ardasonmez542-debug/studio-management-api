using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Sunum için kurgusal örnek kayıtlar. Tarihler çalıştırıldığı güne göre yerleşir.
public static class SampleData
{
    private static readonly string[] Names =
    [
        "Aylin Demir", "Mert Kaya", "Selin Aksoy", "Emre Yıldız", "Zeynep Arslan", "Burak Çelik", "Derya Koç", "Kerem Şahin",
        "Elif Güneş", "Onur Polat", "Ceren Uçar", "Tolga Aydın", "İrem Tunç", "Barış Özkan", "Melis Kurt", "Serkan Doğan",
        "Pınar Erdem", "Umut Kılıç", "Gizem Acar", "Hakan Taş", "Nazlı Bulut", "Cem Yalçın", "Buse Korkmaz", "Volkan Şen"
    ];

    public static void Fill(IGymRepository repository, GymClock clock)
    {
        var today = clock.Today;
        Plan[] plans =
        [
            repository.SavePlan(new(0, "Aylık", 1, 1500, true)),
            repository.SavePlan(new(0, "3 Aylık", 3, 3900, true)),
            repository.SavePlan(new(0, "6 Aylık", 6, 7200, true)),
            repository.SavePlan(new(0, "Yıllık", 12, 12600, true))
        ];
        Room[] rooms =
        [
            repository.SaveRoom(new(0, "Fonksiyonel Alan", 16)),
            repository.SaveRoom(new(0, "Stüdyo", 20)),
            repository.SaveRoom(new(0, "Spinning Salonu", 12))
        ];
        Trainer[] trainers =
        [
            repository.SaveTrainer(new(0, "Ece Tan", "Fonksiyonel antrenman", "0555 000 01 01")),
            repository.SaveTrainer(new(0, "Deniz Er", "Yoga ve esneklik", "0555 000 01 02")),
            repository.SaveTrainer(new(0, "Can Özer", "Spinning ve kondisyon", "0555 000 01 03")),
            repository.SaveTrainer(new(0, "Ada Soylu", "Pilates", "0555 000 01 04"))
        ];
        ClassType[] types = new[] { "HIIT", "Yoga", "Spinning", "Pilates", "Kuvvet" }.Select(x => repository.SaveClassType(new(0, x))).ToArray();

        string[] methods = ["Kart", "Nakit", "Havale"];
        var members = new List<(Member Member, DateOnly EndsOn)>();
        for (var i = 0; i < Names.Length; i++)
        {
            var joined = today.AddDays(-(20 + i * 37 % 170));
            var member = repository.SaveMember(new(0, Names[i], $"0555 000 02 {i + 1:00}", $"uye{i + 1:00}@example.com", joined, "", true));
            var ends = today.AddDays(-1);
            // Son üye henüz paket almamıştır; bir öncekinin süresi dolmuştur.
            if (i < Names.Length - 1)
            {
                var starts = joined;
                var plan = plans[i % 4];
                while (true)
                {
                    ends = starts.AddMonths(plan.Months).AddDays(-1);
                    var isCurrent = ends >= today;
                    var stop = isCurrent || i is 22 or 16;
                    // Bazı güncel üyeliklerde ödemenin yarısı alınmıştır.
                    var paid = isCurrent && i % 6 == 3 ? plan.Price / 2 : plan.Price;
                    repository.AddMembership(new(0, member.Id, plan.Id, starts, ends, plan.Price, null),
                        new(0, 0, paid, starts, methods[i % 3]));
                    if (stop) break;
                    starts = ends.AddDays(1);
                }
            }
            members.Add((member, ends));
        }

        for (var day = -6; day <= 0; day++)
        {
            var date = today.AddDays(day);
            for (var i = 0; i < members.Count; i++)
            {
                if (members[i].EndsOn < date || members[i].Member.JoinedOn > date || (i * 5 + day * 3 + 30) % 7 > 2) continue;
                var at = clock.ToUtc(date, new TimeOnly(8 + i * 3 % 13, i * 17 % 60));
                // Bugün için gelecekteki bir saate giriş yazılmaz.
                if (at < DateTime.UtcNow) repository.AddCheckIn(new(0, members[i].Member.Id, at));
            }
        }

        (int Hour, int Minute, int Type, int Room, int Trainer, int Duration)[] slots =
            [(9, 0, 1, 1, 1, 60), (12, 30, 0, 0, 0, 45), (18, 0, 2, 2, 2, 45), (19, 0, 3, 1, 3, 50), (20, 0, 4, 0, 0, 60)];
        for (var day = -6; day <= 13; day++)
        {
            var date = today.AddDays(day);
            for (var s = 0; s < slots.Length; s++)
            {
                if ((day + 6 + s) % 4 == 3) continue;
                var slot = slots[s];
                var capacity = slot.Room == 2 ? 12 : 14;
                var session = repository.SaveSession(new(0, date, new TimeOnly(slot.Hour, slot.Minute), slot.Duration,
                    types[slot.Type].Id, rooms[slot.Room].Id, trainers[slot.Trainer].Id, capacity));
                var wanted = day > 3 ? 0 : 4 + (day + 6 + s * 3) % 9;
                foreach (var member in members.Where(x => x.EndsOn >= date && x.Member.JoinedOn <= date).Skip(s * 2).Take(wanted))
                    repository.AddBooking(new(session.Id, member.Member.Id));
            }
        }
    }
}
