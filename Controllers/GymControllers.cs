using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Controller'lar isteği alır, işi servise bırakır. Hepsi yönetici girişi ister (Program.cs).

[ApiController, Route("api/dashboard"), Tags("1. Genel Bakış")]
public class DashboardController(DashboardService service) : ControllerBase
{
    [HttpGet("getDashboard"), EndpointSummary("Genel Bakış sayıları, grafikler ve bugünkü dersler")] public ActionResult<DashboardDto> Get() => Ok(service.Get());
}

[ApiController, Route("api/members"), Tags("2. Üyeler")]
public class MembersController(MemberService members, CheckInService checkIns, SessionService sessions) : ControllerBase
{
    [HttpGet("getMembers"), EndpointSummary("Bütün üyeler, üyelik durumu ve borçlarıyla")] public ActionResult<IReadOnlyList<MemberDto>> GetAll() => Ok(members.GetMembers());

    [HttpGet("getMemberById/{id:int}"), EndpointSummary("Tek üye: üyelikler, ödemeler, girişler ve rezervasyonlar")]
    public ActionResult<MemberDetailDto> GetById(int id) => Ok(new MemberDetailDto(members.GetMember(id), members.GetMemberships(id),
        members.GetPayments().Where(x => x.MemberId == id).ToArray(), checkIns.GetRecentFor(id), sessions.GetUpcomingFor(id)));

    [HttpPost("createMember"), EndpointSummary("Yeni üye ekle")]
    public ActionResult<MemberDto> Create(MemberRequest request)
    {
        var member = members.Save(0, request);
        return CreatedAtAction(nameof(GetById), new { id = member.Id }, member);
    }
    [HttpPut("updateMember/{id:int}"), EndpointSummary("Üye bilgilerini güncelle")] public ActionResult<MemberDto> Update(int id, MemberRequest request) => Ok(members.Save(id, request));
    [HttpPut("setMemberActive/{id:int}"), EndpointSummary("Üyeyi arşivle veya arşivden çıkar")] public ActionResult<MemberDto> SetActive(int id, ActiveRequest request) => Ok(members.SetActive(id, request.IsActive!.Value));
    [HttpPost("sellMembership/{id:int}"), EndpointSummary("Üyeye paket sat")] public ActionResult<MemberDto> Sell(int id, MembershipRequest request) => Ok(members.SellMembership(id, request));
}

[ApiController, Route("api/memberships"), Tags("3. Üyelik ve Ödemeler")]
public class MembershipsController(MemberService service) : ControllerBase
{
    [HttpGet("getPayments"), EndpointSummary("Seçilen ayın tahsilatları ve bekleyen borçlar")] public ActionResult<PaymentsDto> GetPayments([FromQuery] string? month) => Ok(service.GetPayments(month));
    [HttpPost("addPayment/{id:int}"), EndpointSummary("Üyeliğin kalan borcuna ödeme al")] public ActionResult<MemberDto> AddPayment(int id, PaymentRequest request) => Ok(service.AddPayment(id, request));
    [HttpPost("cancelMembership/{id:int}"), EndpointSummary("Üyeliği iptal et")] public ActionResult<MemberDto> Cancel(int id) => Ok(service.CancelMembership(id));
}

[ApiController, Route("api/check-ins"), Tags("4. Giriş Kaydı")]
public class CheckInsController(CheckInService service) : ControllerBase
{
    [HttpGet("getCheckIns"), EndpointSummary("Seçilen günün girişleri")] public ActionResult<IReadOnlyList<CheckInDto>> Get([FromQuery] DateOnly? date) => Ok(service.GetDay(date));
    [HttpPost("createCheckIn"), EndpointSummary("Üyenin girişini kaydet")] public ActionResult<IReadOnlyList<CheckInDto>> Create(MemberIdRequest request) => Ok(service.CheckIn(request.MemberId));
    [HttpDelete("deleteCheckIn/{id:int}"), EndpointSummary("Yanlış girişi sil")] public IActionResult Delete(int id) { service.Delete(id); return NoContent(); }
}

[ApiController, Route("api/sessions"), Tags("5. Ders Programı")]
public class SessionsController(SessionService service) : ControllerBase
{
    [HttpGet("getSessions"), EndpointSummary("İki tarih arasındaki dersler")] public ActionResult<IReadOnlyList<SessionDto>> Get([FromQuery] DateOnly from, [FromQuery] DateOnly to) => Ok(service.GetSessions(from, to));
    [HttpGet("getSessionById/{id:int}"), EndpointSummary("Tek ders")] public ActionResult<SessionDto> GetById(int id) => Ok(service.GetSession(id));
    [HttpPost("createSession"), EndpointSummary("Programa ders ekle")]
    public ActionResult<SessionDto> Create(SessionRequest request)
    {
        var session = service.Save(0, request);
        return CreatedAtAction(nameof(GetById), new { id = session.Id }, session);
    }
    [HttpPut("updateSession/{id:int}"), EndpointSummary("Dersi güncelle")] public ActionResult<SessionDto> Update(int id, SessionRequest request) => Ok(service.Save(id, request));
    [HttpDelete("deleteSession/{id:int}"), EndpointSummary("Dersi ve rezervasyonlarını sil")] public IActionResult Delete(int id) { service.Delete(id); return NoContent(); }

    [HttpGet("getAttendees/{id:int}"), EndpointSummary("Dersin katılımcıları")] public ActionResult<IReadOnlyList<PersonDto>> GetAttendees(int id) => Ok(service.GetAttendees(id));
    [HttpPost("bookMember/{id:int}"), EndpointSummary("Üyeyi derse yaz")] public ActionResult<IReadOnlyList<PersonDto>> Book(int id, MemberIdRequest request) => Ok(service.Book(id, request.MemberId));
    [HttpDelete("cancelBooking/{id:int}/{memberId:int}"), EndpointSummary("Üyeyi dersten çıkar")] public ActionResult<IReadOnlyList<PersonDto>> CancelBooking(int id, int memberId) => Ok(service.CancelBooking(id, memberId));
}

[ApiController, Route("api/plans"), Tags("6. Paketler")]
public class PlansController(CatalogService service) : ControllerBase
{
    [HttpGet("getPlans"), EndpointSummary("Üyelik paketleri")] public ActionResult<IReadOnlyList<Plan>> Get() => Ok(service.GetPlans());
    [HttpPost("createPlan"), EndpointSummary("Yeni paket")] public ActionResult<Plan> Create(PlanRequest request) => Ok(service.SavePlan(0, request));
    [HttpPut("updatePlan/{id:int}"), EndpointSummary("Paketi güncelle")] public ActionResult<Plan> Update(int id, PlanRequest request) => Ok(service.SavePlan(id, request));
    [HttpPut("setPlanActive/{id:int}"), EndpointSummary("Paketi satışa aç veya kapat")] public ActionResult<Plan> SetActive(int id, ActiveRequest request) => Ok(service.SetPlanActive(id, request.IsActive!.Value));
}

[ApiController, Route("api/rooms"), Tags("8. Salonlar")]
public class RoomsController(CatalogService service) : ControllerBase
{
    [HttpGet("getRooms"), EndpointSummary("Salonlar")] public ActionResult<IReadOnlyList<Room>> Get() => Ok(service.GetRooms());
    [HttpPost("createRoom"), EndpointSummary("Yeni salon")] public ActionResult<Room> Create(RoomRequest request) => Ok(service.SaveRoom(0, request));
    [HttpPut("updateRoom/{id:int}"), EndpointSummary("Salonu güncelle")] public ActionResult<Room> Update(int id, RoomRequest request) => Ok(service.SaveRoom(id, request));
    [HttpDelete("deleteRoom/{id:int}"), EndpointSummary("Kullanılmayan salonu sil")] public IActionResult Delete(int id) { service.DeleteRoom(id); return NoContent(); }
}

[ApiController, Route("api/trainers"), Tags("7. Eğitmenler")]
public class TrainersController(CatalogService service) : ControllerBase
{
    [HttpGet("getTrainers"), EndpointSummary("Eğitmenler")] public ActionResult<IReadOnlyList<Trainer>> Get() => Ok(service.GetTrainers());
    [HttpPost("createTrainer"), EndpointSummary("Yeni eğitmen")] public ActionResult<Trainer> Create(TrainerRequest request) => Ok(service.SaveTrainer(0, request));
    [HttpPut("updateTrainer/{id:int}"), EndpointSummary("Eğitmeni güncelle")] public ActionResult<Trainer> Update(int id, TrainerRequest request) => Ok(service.SaveTrainer(id, request));
    [HttpDelete("deleteTrainer/{id:int}"), EndpointSummary("Dersi olmayan eğitmeni sil")] public IActionResult Delete(int id) { service.DeleteTrainer(id); return NoContent(); }
}

[ApiController, Route("api/class-types"), Tags("9. Ders Türleri")]
public class ClassTypesController(CatalogService service) : ControllerBase
{
    [HttpGet("getClassTypes"), EndpointSummary("Ders türleri")] public ActionResult<IReadOnlyList<ClassType>> Get() => Ok(service.GetClassTypes());
    [HttpPost("createClassType"), EndpointSummary("Yeni ders türü")] public ActionResult<ClassType> Create(ClassTypeRequest request) => Ok(service.SaveClassType(0, request));
    [HttpPut("updateClassType/{id:int}"), EndpointSummary("Ders türünü güncelle")] public ActionResult<ClassType> Update(int id, ClassTypeRequest request) => Ok(service.SaveClassType(id, request));
    [HttpDelete("deleteClassType/{id:int}"), EndpointSummary("Kullanılmayan ders türünü sil")] public IActionResult Delete(int id) { service.DeleteClassType(id); return NoContent(); }
}
