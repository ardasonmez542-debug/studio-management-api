using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

[ApiController]
[Route("api/plans")]
[Tags("6. Paketler")]
public class PlansController(CatalogService service) : ControllerBase
{
    [HttpGet("getPlans")]
    [EndpointSummary("Üyelik paketleri")]
    public ActionResult<List<Plan>> GetAll()
    {
        return Ok(service.GetPlans());
    }

    [HttpPost("createPlan")]
    [EndpointSummary("Yeni paket")]
    public ActionResult<Plan> Create(PlanRequest request)
    {
        return Ok(service.CreatePlan(request));
    }

    [HttpPut("updatePlan/{id:int}")]
    [EndpointSummary("Paketi güncelle")]
    public ActionResult<Plan> Update(int id, PlanRequest request)
    {
        return Ok(service.UpdatePlan(id, request));
    }

    // Paket silinmez; satışa kapatılır ve eski üyeliklerde görünmeye devam eder.
    [HttpPut("setPlanActive/{id:int}")]
    [EndpointSummary("Paketi satışa aç veya kapat")]
    public ActionResult<Plan> SetActive(int id, ActiveRequest request)
    {
        return Ok(service.SetPlanActive(id, request.IsActive!.Value));
    }
}
