using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StudioManagement.DTOs;

namespace StudioManagement.Controllers;

public record AdminAccount(string Username, string Password);

// Yönetici girişi. Oturum, JavaScript'in okuyamadığı bir çerezde tutulur.
[ApiController, Route("api/auth"), Tags("0. Yönetici Girişi")]
public class AuthController(AdminAccount admin) : ControllerBase
{
    [AllowAnonymous, EnableRateLimiting("login"), HttpPost("login"), EndpointSummary("Giriş yap (diğer istekler için önce bunu çalıştırın)")]
    public async Task<ActionResult<AdminDto>> Login(LoginRequest request)
    {
        // İkisi de her zaman karşılaştırılır; yanıt hangisinin yanlış olduğunu belli etmez.
        if (!(Same(request.Username.Trim(), admin.Username) & Same(request.Password, admin.Password)))
            return Problem(statusCode: 401, title: "Giriş yapılamadı.", detail: "Kullanıcı adı veya şifre hatalı.");
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, admin.Username)], CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return Ok(new AdminDto(admin.Username));
    }

    [HttpPost("logout"), EndpointSummary("Çıkış yap")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }

    [HttpGet("getCurrentAdmin"), EndpointSummary("Açık oturumdaki yönetici")]
    public ActionResult<AdminDto> GetCurrentAdmin() => Ok(new AdminDto(User.Identity!.Name!));

    private static bool Same(string left, string right) => CryptographicOperations.FixedTimeEquals(
        SHA256.HashData(Encoding.UTF8.GetBytes(left)), SHA256.HashData(Encoding.UTF8.GetBytes(right)));
}
