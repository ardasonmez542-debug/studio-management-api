using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Yönetici panelindeki tanımlar: paketler, salonlar, eğitmenler ve ders türleri.
public class CatalogService(IGymRepository repository, GymClock clock)
{
    public IReadOnlyList<Plan> GetPlans() => repository.GetPlans();
    public Plan SavePlan(int id, PlanRequest request)
    {
        var active = id == 0 || Find(repository.GetPlans(), x => x.Id == id, "Paket").IsActive;
        if (decimal.Round(request.Price, 2) != request.Price)
            throw new System.ComponentModel.DataAnnotations.ValidationException("Fiyat en fazla iki ondalık basamaklı olabilir.");
        return repository.SavePlan(new Plan(id, request.Name.Trim(), request.Months, request.Price, active));
    }
    // Satılmış paket silinmez; satışa kapatılır ve eski üyeliklerde görünmeye devam eder.
    public Plan SetPlanActive(int id, bool active) =>
        repository.SavePlan(Find(repository.GetPlans(), x => x.Id == id, "Paket") with { IsActive = active });

    public IReadOnlyList<Room> GetRooms() => repository.GetRooms();
    public Room SaveRoom(int id, RoomRequest request)
    {
        if (id != 0)
        {
            Find(repository.GetRooms(), x => x.Id == id, "Salon");
            var largest = repository.GetSessions(clock.Today).Where(x => x.RoomId == id).Select(x => x.Capacity).DefaultIfEmpty(0).Max();
            if (request.Capacity < largest)
                throw new ConflictException($"Bu salonda {largest} kişilik bir ders planlı. Önce dersin kontenjanını düşürün.");
        }
        return repository.SaveRoom(new Room(id, request.Name.Trim(), request.Capacity));
    }
    public void DeleteRoom(int id)
    {
        EnsureUnused(x => x.RoomId == id, "Bu salon ders programında kullanılıyor, silinemez.");
        repository.DeleteRoom(id);
    }

    public IReadOnlyList<Trainer> GetTrainers() => repository.GetTrainers();
    public Trainer SaveTrainer(int id, TrainerRequest request) =>
        repository.SaveTrainer(new Trainer(id, request.Name.Trim(), request.Specialty?.Trim() ?? "", request.Phone?.Trim() ?? ""));
    public void DeleteTrainer(int id)
    {
        EnsureUnused(x => x.TrainerId == id, "Bu eğitmenin programda dersi var, silinemez.");
        repository.DeleteTrainer(id);
    }

    public IReadOnlyList<ClassType> GetClassTypes() => repository.GetClassTypes();
    public ClassType SaveClassType(int id, ClassTypeRequest request) => repository.SaveClassType(new ClassType(id, request.Name.Trim()));
    public void DeleteClassType(int id)
    {
        EnsureUnused(x => x.ClassTypeId == id, "Bu ders türü programda kullanılıyor, silinemez.");
        repository.DeleteClassType(id);
    }

    private void EnsureUnused(Func<Session, bool> uses, string message)
    {
        if (repository.GetSessions().Any(uses)) throw new ConflictException(message);
    }
    private static T Find<T>(IReadOnlyList<T> items, Func<T, bool> match, string label) where T : class =>
        items.FirstOrDefault(match) ?? throw new KeyNotFoundException($"{label} bulunamadı.");
}
