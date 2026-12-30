using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Controller isteği alır, işi servise bırakır ve yanıtı döndürür.
[ApiController]
[Route("api/members")]
[Tags("2. Üyeler")]
public class MembersController(
    MemberService members,
    MembershipService memberships,
    PaymentService payments,
    CheckInService checkIns,
    SessionService sessions) : ControllerBase
{
    [HttpGet("getMembers")]
    [EndpointSummary("Bütün üyeler, üyelik durumu ve borçlarıyla")]
    public ActionResult<List<MemberDto>> GetAll()
    {
        return Ok(members.GetMembers());
    }

    [HttpGet("getMemberById/{id:int}")]
    [EndpointSummary("Tek üye: üyelikler, ödemeler, girişler ve rezervasyonlar")]
    public ActionResult<MemberDetailDto> GetById(int id)
    {
        return Ok(new MemberDetailDto(
            members.GetMember(id),
            members.GetMemberships(id),
            payments.GetForMember(id),
            checkIns.GetRecentForMember(id),
            sessions.GetUpcomingForMember(id)));
    }

    [HttpPost("createMember")]
    [EndpointSummary("Yeni üye ekle")]
    public ActionResult<MemberDto> Create(MemberRequest request)
    {
        var member = members.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = member.Id }, member);
    }

    [HttpPut("updateMember/{id:int}")]
    [EndpointSummary("Üye bilgilerini güncelle")]
    public ActionResult<MemberDto> Update(int id, MemberRequest request)
    {
        return Ok(members.Update(id, request));
    }

    [HttpPut("setMemberActive/{id:int}")]
    [EndpointSummary("Üyeyi arşivle veya arşivden çıkar")]
    public ActionResult<MemberDto> SetActive(int id, ActiveRequest request)
    {
        return Ok(members.SetActive(id, request.IsActive!.Value));
    }

    [HttpPost("sellMembership/{id:int}")]
    [EndpointSummary("Üyeye paket sat")]
    public ActionResult<MemberDto> SellMembership(int id, MembershipRequest request)
    {
        return Ok(memberships.Sell(id, request));
    }
}
