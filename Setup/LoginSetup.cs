using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using StudioManagement.Controllers;

namespace StudioManagement.Setup;

// Yönetici girişi: oturum çerezi, giriş zorunluluğu ve şifre deneme sınırı.
public static class LoginSetup
{
    public static void AddAdminLogin(this WebApplicationBuilder builder)
    {
        var username = builder.Configuration["Admin:Username"];
        var password = builder.Configuration["Admin:Password"];
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Yönetici hesabı eksik: Admin:Username ve Admin:Password değerlerini ayarlayın.");
        builder.Services.AddSingleton(new AdminAccount(username, password));

        var development = builder.Environment.IsDevelopment();
        builder.Services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "gym_admin";
                // Çerezi JavaScript okuyamaz.
                options.Cookie.HttpOnly = true;
                // Başka bir site, yöneticinin oturumunu kullanarak istek gönderemez.
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.Cookie.SecurePolicy = development ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
                options.ExpireTimeSpan = TimeSpan.FromHours(12);

                // API giriş sayfasına yönlendirmez, hata kodu döndürür; giriş ekranını React gösterir.
                options.Events.OnRedirectToLogin = context => ReturnStatus(context.Response, 401);
                options.Events.OnRedirectToAccessDenied = context => ReturnStatus(context.Response, 403);
            });

        // [AllowAnonymous] yazmayan her adres giriş ister.
        var signedIn = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
        builder.Services.AddAuthorizationBuilder().SetFallbackPolicy(signedIn);

        // Şifre dakikada en fazla 10 kez denenebilir.
        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = 429;
            options.AddFixedWindowLimiter("login", limiter =>
            {
                limiter.PermitLimit = 10;
                limiter.Window = TimeSpan.FromMinutes(1);
            });
        });
    }

    // CORS: tarayıcıda yalnızca izin verilen adresteki React paneli API'yi kullanabilir.
    public static void AddReactAccess(this WebApplicationBuilder builder)
    {
        var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
            .WithOrigins(origins)
            .WithMethods("GET", "POST", "PUT", "DELETE")
            .WithHeaders("Content-Type")
            .AllowCredentials()));
    }

    private static Task ReturnStatus(HttpResponse response, int status)
    {
        response.StatusCode = status;
        return Task.CompletedTask;
    }
}
