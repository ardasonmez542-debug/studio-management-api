using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

[ApiController]
[Route("api/sessions")]
[Tags("5. Ders Programı")]
public class SessionsController(SessionService service) : ControllerBase
{
    [HttpGet("getSessions")]
    [EndpointSummary("İki tarih arasındaki dersler")]
    public ActionResult<List<SessionDto>> GetSessions([FromQuery] DateOnly from, [FromQuery] DateOnly to)
    {
        return Ok(service.GetSessions(from, to));
    }

    [HttpGet("getSessionById/{id:int}")]
    [EndpointSummary("Tek ders")]
    public ActionResult<SessionDto> GetById(int id)
    {
        return Ok(service.GetSession(id));
    }

    [HttpPost("createSession")]
    [EndpointSummary("Programa ders ekle")]
    public ActionResult<SessionDto> Create(SessionRequest request)
    {
        var session = service.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = session.Id }, session);
    }

    [HttpPut("updateSession/{id:int}")]
    [EndpointSummary("Dersi güncelle")]
    public ActionResult<SessionDto> Update(int id, SessionRequest request)
    {
        return Ok(service.Update(id, request));
    }

    [HttpDelete("deleteSession/{id:int}")]
    [EndpointSummary("Dersi ve rezervasyonlarını sil")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }

    [HttpGet("getAttendees/{id:int}")]
    [EndpointSummary("Dersin katılımcıları")]
    public ActionResult<List<PersonDto>> GetAttendees(int id)
    {
        return Ok(service.GetAttendees(id));
    }

    [HttpPost("bookMember/{id:int}")]
    [EndpointSummary("Üyeyi derse yaz")]
    public ActionResult<List<PersonDto>> Book(int id, MemberIdRequest request)
    {
        return Ok(service.Book(id, request.MemberId));
    }

    [HttpDelete("cancelBooking/{id:int}/{memberId:int}")]
    [EndpointSummary("Üyeyi dersten çıkar")]
    public ActionResult<List<PersonDto>> CancelBooking(int id, int memberId)
    {
        return Ok(service.CancelBooking(id, memberId));
    }
}
