using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

[ApiController]
[Route("api/trainers")]
[Tags("7. Eğitmenler")]
public class TrainersController(CatalogService service) : ControllerBase
{
    [HttpGet("getTrainers")]
    [EndpointSummary("Eğitmenler")]
    public ActionResult<List<Trainer>> GetAll()
    {
        return Ok(service.GetTrainers());
    }

    [HttpPost("createTrainer")]
    [EndpointSummary("Yeni eğitmen")]
    public ActionResult<Trainer> Create(TrainerRequest request)
    {
        return Ok(service.CreateTrainer(request));
    }

    [HttpPut("updateTrainer/{id:int}")]
    [EndpointSummary("Eğitmeni güncelle")]
    public ActionResult<Trainer> Update(int id, TrainerRequest request)
    {
        return Ok(service.UpdateTrainer(id, request));
    }

    [HttpDelete("deleteTrainer/{id:int}")]
    [EndpointSummary("Dersi olmayan eğitmeni sil")]
    public IActionResult Delete(int id)
    {
        service.DeleteTrainer(id);
        return NoContent();
    }
}
