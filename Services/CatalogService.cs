using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Yönetim bölümündeki dört liste: paketler, eğitmenler, salonlar ve ders türleri.
public class CatalogService(IGymRepository repository, GymClock clock)
{
    // ---- Paketler ----
    public List<Plan> GetPlans() => repository.GetPlans();

    public Plan CreatePlan(PlanRequest request)
    {
        CheckPrice(request.Price);
        return repository.SavePlan(new Plan(0, request.Name.Trim(), request.Months, request.Price, true));
    }

    public Plan UpdatePlan(int id, PlanRequest request)
    {
        var plan = RequirePlan(id);
        CheckPrice(request.Price);
        return repository.SavePlan(plan with { Name = request.Name.Trim(), Months = request.Months, Price = request.Price });
    }

    // Satılmış paket silinmez; satışa kapatılır ve eski üyeliklerde görünmeye devam eder.
    public Plan SetPlanActive(int id, bool active)
    {
        return repository.SavePlan(RequirePlan(id) with { IsActive = active });
    }

    private Plan RequirePlan(int id)
    {
        return repository.GetPlans().FirstOrDefault(plan => plan.Id == id)
            ?? throw new KeyNotFoundException("Paket bulunamadı.");
    }

    private static void CheckPrice(decimal price)
    {
        if (decimal.Round(price, 2) != price) throw new ValidationException("Fiyat en fazla iki ondalık basamaklı olabilir.");
    }

    // ---- Eğitmenler ----
    public List<Trainer> GetTrainers() => repository.GetTrainers();

    public Trainer CreateTrainer(TrainerRequest request) => SaveTrainer(0, request);

    public Trainer UpdateTrainer(int id, TrainerRequest request) => SaveTrainer(id, request);

    public void DeleteTrainer(int id)
    {
        if (repository.GetSessions().Any(session => session.TrainerId == id))
            throw new ConflictException("Bu eğitmenin programda dersi var, silinemez.");
        repository.DeleteTrainer(id);
    }

    private Trainer SaveTrainer(int id, TrainerRequest request)
    {
        var specialty = request.Specialty?.Trim() ?? "";
        var phone = request.Phone?.Trim() ?? "";
        return repository.SaveTrainer(new Trainer(id, request.Name.Trim(), specialty, phone));
    }

    // ---- Salonlar ----
    public List<Room> GetRooms() => repository.GetRooms();

    public Room CreateRoom(RoomRequest request)
    {
        return repository.SaveRoom(new Room(0, request.Name.Trim(), request.Capacity));
    }

    public Room UpdateRoom(int id, RoomRequest request)
    {
        // Salon, içinde planlanmış en kalabalık dersten küçük olamaz.
        var tooLarge = repository.GetSessions(from: clock.Today)
            .Where(session => session.RoomId == id && session.Capacity > request.Capacity)
            .MaxBy(session => session.Capacity);
        if (tooLarge is not null)
            throw new ConflictException($"Bu salonda {tooLarge.Capacity} kişilik bir ders planlı. Önce dersin kontenjanını düşürün.");

        return repository.SaveRoom(new Room(id, request.Name.Trim(), request.Capacity));
    }

    public void DeleteRoom(int id)
    {
        if (repository.GetSessions().Any(session => session.RoomId == id))
            throw new ConflictException("Bu salon ders programında kullanılıyor, silinemez.");
        repository.DeleteRoom(id);
    }

    // ---- Ders türleri ----
    public List<ClassType> GetClassTypes() => repository.GetClassTypes();

    public ClassType CreateClassType(ClassTypeRequest request)
    {
        return repository.SaveClassType(new ClassType(0, request.Name.Trim()));
    }

    public ClassType UpdateClassType(int id, ClassTypeRequest request)
    {
        return repository.SaveClassType(new ClassType(id, request.Name.Trim()));
    }

    public void DeleteClassType(int id)
    {
        if (repository.GetSessions().Any(session => session.ClassTypeId == id))
            throw new ConflictException("Bu ders türü programda kullanılıyor, silinemez.");
        repository.DeleteClassType(id);
    }
}
