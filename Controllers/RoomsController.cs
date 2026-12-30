using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

[ApiController]
[Route("api/rooms")]
[Tags("8. Salonlar")]
public class RoomsController(CatalogService service) : ControllerBase
{
    [HttpGet("getRooms")]
    [EndpointSummary("Salonlar")]
    public ActionResult<List<Room>> GetAll()
    {
        return Ok(service.GetRooms());
    }

    [HttpPost("createRoom")]
    [EndpointSummary("Yeni salon")]
    public ActionResult<Room> Create(RoomRequest request)
    {
        return Ok(service.CreateRoom(request));
    }

    [HttpPut("updateRoom/{id:int}")]
    [EndpointSummary("Salonu güncelle")]
    public ActionResult<Room> Update(int id, RoomRequest request)
    {
        return Ok(service.UpdateRoom(id, request));
    }

    [HttpDelete("deleteRoom/{id:int}")]
    [EndpointSummary("Kullanılmayan salonu sil")]
    public IActionResult Delete(int id)
    {
        service.DeleteRoom(id);
        return NoContent();
    }
}
