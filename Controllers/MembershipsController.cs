using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

[ApiController]
[Route("api/memberships")]
[Tags("3. Üyelik ve Ödemeler")]
public class MembershipsController(MembershipService memberships, PaymentService payments) : ControllerBase
{
    [HttpGet("getPayments")]
    [EndpointSummary("Seçilen ayın tahsilatları ve bekleyen borçlar")]
    public ActionResult<PaymentsDto> GetPayments([FromQuery] string? month)
    {
        return Ok(payments.GetMonth(month));
    }

    [HttpPost("addPayment/{id:int}")]
    [EndpointSummary("Üyeliğin kalan borcuna ödeme al")]
    public ActionResult<MemberDto> AddPayment(int id, PaymentRequest request)
    {
        return Ok(payments.Add(id, request));
    }

    [HttpPost("cancelMembership/{id:int}")]
    [EndpointSummary("Üyeliği iptal et")]
    public ActionResult<MemberDto> Cancel(int id)
    {
        return Ok(memberships.Cancel(id));
    }
}
