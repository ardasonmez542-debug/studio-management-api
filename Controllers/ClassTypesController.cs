using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

[ApiController]
[Route("api/class-types")]
[Tags("9. Ders Türleri")]
public class ClassTypesController(CatalogService service) : ControllerBase
{
    [HttpGet("getClassTypes")]
    [EndpointSummary("Ders türleri")]
    public ActionResult<List<ClassType>> GetAll()
    {
        return Ok(service.GetClassTypes());
    }

    [HttpPost("createClassType")]
    [EndpointSummary("Yeni ders türü")]
    public ActionResult<ClassType> Create(ClassTypeRequest request)
    {
        return Ok(service.CreateClassType(request));
    }

    [HttpPut("updateClassType/{id:int}")]
    [EndpointSummary("Ders türünü güncelle")]
    public ActionResult<ClassType> Update(int id, ClassTypeRequest request)
    {
        return Ok(service.UpdateClassType(id, request));
    }

    [HttpDelete("deleteClassType/{id:int}")]
    [EndpointSummary("Kullanılmayan ders türünü sil")]
    public IActionResult Delete(int id)
    {
        service.DeleteClassType(id);
        return NoContent();
    }
}
