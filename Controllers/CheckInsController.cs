using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

[ApiController]
[Route("api/check-ins")]
[Tags("4. Giriş Kaydı")]
public class CheckInsController(CheckInService service) : ControllerBase
{
    [HttpGet("getCheckIns")]
    [EndpointSummary("Seçilen günün girişleri")]
    public ActionResult<List<CheckInDto>> GetDay([FromQuery] DateOnly? date)
    {
        return Ok(service.GetDay(date));
    }

    [HttpPost("createCheckIn")]
    [EndpointSummary("Üyenin girişini kaydet")]
    public ActionResult<List<CheckInDto>> Create(MemberIdRequest request)
    {
        return Ok(service.CheckIn(request.MemberId));
    }

    [HttpDelete("deleteCheckIn/{id:int}")]
    [EndpointSummary("Yanlış girişi sil")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }
}
