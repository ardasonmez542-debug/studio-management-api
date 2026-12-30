using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

[ApiController]
[Route("api/dashboard")]
[Tags("1. Genel Bakış")]
public class DashboardController(DashboardService service) : ControllerBase
{
    [HttpGet("getDashboard")]
    [EndpointSummary("Genel Bakış sayıları, grafikler ve bugünkü dersler")]
    public ActionResult<DashboardDto> GetDashboard()
    {
        return Ok(service.GetDashboard());
    }
}
