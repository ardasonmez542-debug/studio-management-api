using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Controller'lar isteği alır, işi servise bırakır. Hepsi yönetici girişi ister (Program.cs).

[ApiController, Route("api/dashboard")]
public class DashboardController(DashboardService service) : ControllerBase
{
    [HttpGet("getDashboard")] public ActionResult<DashboardDto> Get() => Ok(service.Get());
}

[ApiController, Route("api/members")]
public class MembersController(MemberService members, CheckInService checkIns, SessionService sessions) : ControllerBase
{
    [HttpGet("getMembers")] public ActionResult<IReadOnlyList<MemberDto>> GetAll() => Ok(members.GetMembers());

    [HttpGet("getMemberById/{id:int}")]
    public ActionResult<MemberDetailDto> GetById(int id) => Ok(new MemberDetailDto(members.GetMember(id), members.GetMemberships(id),
        members.GetPayments().Where(x => x.MemberId == id).ToArray(), checkIns.GetRecentFor(id), sessions.GetUpcomingFor(id)));

    [HttpPost("createMember")]
    public ActionResult<MemberDto> Create(MemberRequest request)
    {
        var member = members.Save(0, request);
        return CreatedAtAction(nameof(GetById), new { id = member.Id }, member);
    }
    [HttpPut("updateMember/{id:int}")] public ActionResult<MemberDto> Update(int id, MemberRequest request) => Ok(members.Save(id, request));
    [HttpPut("setMemberActive/{id:int}")] public ActionResult<MemberDto> SetActive(int id, ActiveRequest request) => Ok(members.SetActive(id, request.IsActive!.Value));
    [HttpPost("sellMembership/{id:int}")] public ActionResult<MemberDto> Sell(int id, MembershipRequest request) => Ok(members.SellMembership(id, request));
}

[ApiController, Route("api/memberships")]
public class MembershipsController(MemberService service) : ControllerBase
{
    [HttpGet("getPayments")] public ActionResult<PaymentsDto> GetPayments([FromQuery] string? month) => Ok(service.GetPayments(month));
    [HttpPost("addPayment/{id:int}")] public ActionResult<MemberDto> AddPayment(int id, PaymentRequest request) => Ok(service.AddPayment(id, request));
    [HttpPost("cancelMembership/{id:int}")] public ActionResult<MemberDto> Cancel(int id) => Ok(service.CancelMembership(id));
}

[ApiController, Route("api/check-ins")]
public class CheckInsController(CheckInService service) : ControllerBase
{
    [HttpGet("getCheckIns")] public ActionResult<IReadOnlyList<CheckInDto>> Get([FromQuery] DateOnly? date) => Ok(service.GetDay(date));
    [HttpPost("createCheckIn")] public ActionResult<IReadOnlyList<CheckInDto>> Create(MemberIdRequest request) => Ok(service.CheckIn(request.MemberId));
    [HttpDelete("deleteCheckIn/{id:int}")] public IActionResult Delete(int id) { service.Delete(id); return NoContent(); }
}

[ApiController, Route("api/sessions")]
public class SessionsController(SessionService service) : ControllerBase
{
    [HttpGet("getSessions")] public ActionResult<IReadOnlyList<SessionDto>> Get([FromQuery] DateOnly from, [FromQuery] DateOnly to) => Ok(service.GetSessions(from, to));
    [HttpGet("getSessionById/{id:int}")] public ActionResult<SessionDto> GetById(int id) => Ok(service.GetSession(id));
    [HttpPost("createSession")]
    public ActionResult<SessionDto> Create(SessionRequest request)
    {
        var session = service.Save(0, request);
        return CreatedAtAction(nameof(GetById), new { id = session.Id }, session);
    }
    [HttpPut("updateSession/{id:int}")] public ActionResult<SessionDto> Update(int id, SessionRequest request) => Ok(service.Save(id, request));
    [HttpDelete("deleteSession/{id:int}")] public IActionResult Delete(int id) { service.Delete(id); return NoContent(); }

    [HttpGet("getAttendees/{id:int}")] public ActionResult<IReadOnlyList<PersonDto>> GetAttendees(int id) => Ok(service.GetAttendees(id));
    [HttpPost("bookMember/{id:int}")] public ActionResult<IReadOnlyList<PersonDto>> Book(int id, MemberIdRequest request) => Ok(service.Book(id, request.MemberId));
    [HttpDelete("cancelBooking/{id:int}/{memberId:int}")] public ActionResult<IReadOnlyList<PersonDto>> CancelBooking(int id, int memberId) => Ok(service.CancelBooking(id, memberId));
}

[ApiController, Route("api/plans")]
public class PlansController(CatalogService service) : ControllerBase
{
    [HttpGet("getPlans")] public ActionResult<IReadOnlyList<Plan>> Get() => Ok(service.GetPlans());
    [HttpPost("createPlan")] public ActionResult<Plan> Create(PlanRequest request) => Ok(service.SavePlan(0, request));
    [HttpPut("updatePlan/{id:int}")] public ActionResult<Plan> Update(int id, PlanRequest request) => Ok(service.SavePlan(id, request));
    [HttpPut("setPlanActive/{id:int}")] public ActionResult<Plan> SetActive(int id, ActiveRequest request) => Ok(service.SetPlanActive(id, request.IsActive!.Value));
}

[ApiController, Route("api/rooms")]
public class RoomsController(CatalogService service) : ControllerBase
{
    [HttpGet("getRooms")] public ActionResult<IReadOnlyList<Room>> Get() => Ok(service.GetRooms());
    [HttpPost("createRoom")] public ActionResult<Room> Create(RoomRequest request) => Ok(service.SaveRoom(0, request));
    [HttpPut("updateRoom/{id:int}")] public ActionResult<Room> Update(int id, RoomRequest request) => Ok(service.SaveRoom(id, request));
    [HttpDelete("deleteRoom/{id:int}")] public IActionResult Delete(int id) { service.DeleteRoom(id); return NoContent(); }
}

[ApiController, Route("api/trainers")]
public class TrainersController(CatalogService service) : ControllerBase
{
    [HttpGet("getTrainers")] public ActionResult<IReadOnlyList<Trainer>> Get() => Ok(service.GetTrainers());
    [HttpPost("createTrainer")] public ActionResult<Trainer> Create(TrainerRequest request) => Ok(service.SaveTrainer(0, request));
    [HttpPut("updateTrainer/{id:int}")] public ActionResult<Trainer> Update(int id, TrainerRequest request) => Ok(service.SaveTrainer(id, request));
    [HttpDelete("deleteTrainer/{id:int}")] public IActionResult Delete(int id) { service.DeleteTrainer(id); return NoContent(); }
}

[ApiController, Route("api/class-types")]
public class ClassTypesController(CatalogService service) : ControllerBase
{
    [HttpGet("getClassTypes")] public ActionResult<IReadOnlyList<ClassType>> Get() => Ok(service.GetClassTypes());
    [HttpPost("createClassType")] public ActionResult<ClassType> Create(ClassTypeRequest request) => Ok(service.SaveClassType(0, request));
    [HttpPut("updateClassType/{id:int}")] public ActionResult<ClassType> Update(int id, ClassTypeRequest request) => Ok(service.SaveClassType(id, request));
    [HttpDelete("deleteClassType/{id:int}")] public IActionResult Delete(int id) { service.DeleteClassType(id); return NoContent(); }
}
