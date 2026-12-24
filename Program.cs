// API'nin başlangıcı: veri kaynağını, yönetici girişini, tarayıcı erişimini ve adresleri ayarlar.
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Npgsql;
using StudioManagement;
using StudioManagement.Controllers;
using StudioManagement.Repositories;
using StudioManagement.Services;

var builder = WebApplication.CreateBuilder(args);
var development = builder.Environment.IsDevelopment();

// Memory: örnek veri, internet gerekmez. Postgres: Supabase'de kalıcı kayıt.
var provider = builder.Configuration["Storage:Provider"] ?? "Memory";
if (provider is not ("Memory" or "Postgres"))
    throw new InvalidOperationException("Storage:Provider yalnızca Memory veya Postgres olabilir.");

var username = builder.Configuration["Admin:Username"];
var password = builder.Configuration["Admin:Password"];
if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
    throw new InvalidOperationException("Yönetici hesabı eksik: Admin:Username ve Admin:Password değerlerini ayarlayın.");
builder.Services.AddSingleton(new AdminAccount(username, password));

if (Environment.GetEnvironmentVariable("PORT") is { } port)
{
    if (!int.TryParse(port, out var number) || number is < 1024 or > 65535)
        throw new InvalidOperationException("PORT 1024-65535 arasında bir sayı olmalıdır.");
    builder.WebHost.UseUrls($"http://0.0.0.0:{number}");
}

builder.Services.AddControllers(options => options.Filters.Add<ApiExceptionFilter>())
    .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = context =>
        new BadRequestObjectResult(new ValidationProblemDetails(context.ModelState) { Status = 400, Title = "Giriş geçersiz. Alanları kontrol edin." }));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => options.SwaggerDoc("v1", new()
{
    Title = "Forma Spor Salonu API",
    Version = "v1",
    Description = "Önce **0. Yönetici Girişi > login** isteğini çalıştırın; oturum açılınca diğer bütün istekler çalışır."
}));

builder.Services.AddSingleton<GymClock>();
if (provider == "Memory")
{
    builder.Services.AddSingleton<IGymRepository>(services =>
    {
        var repository = new MemoryGymRepository();
        SampleData.Fill(repository, services.GetRequiredService<GymClock>());
        return repository;
    });
}
else
{
    var connection = builder.Configuration.GetConnectionString("GymDatabase");
    if (string.IsNullOrWhiteSpace(connection))
        throw new InvalidOperationException("Supabase bağlantısı ayarlanmamış. python3 scripts/supabase_ayarla.py komutunu çalıştırın.");
    try
    {
        var settings = new NpgsqlConnectionStringBuilder(connection) { IncludeErrorDetail = false };
        builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(settings.ConnectionString));
    }
    catch (ArgumentException)
    {
        throw new InvalidOperationException("Supabase bağlantı bilgisi geçersiz. python3 scripts/supabase_ayarla.py komutunu yeniden çalıştırın.");
    }
    builder.Services.AddSingleton<IGymRepository, PostgresGymRepository>();
}
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<MemberService>();
builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<CheckInService>();
builder.Services.AddScoped<DashboardService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.Name = "gym_admin";
    options.Cookie.HttpOnly = true;
    // Strict: başka bir site, yöneticinin oturumunu kullanarak istek gönderemez.
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = development ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromHours(12);
    // API giriş sayfasına yönlendirmez, 401 döndürür; giriş ekranını React gösterir.
    options.Events.OnRedirectToLogin = context => { context.Response.StatusCode = 401; return Task.CompletedTask; };
    options.Events.OnRedirectToAccessDenied = context => { context.Response.StatusCode = 403; return Task.CompletedTask; };
});
// Açıkça izin verilmeyen her adres giriş ister.
builder.Services.AddAuthorizationBuilder().SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
// Şifre denemelerini sınırlar.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.AddFixedWindowLimiter("login", limiter => { limiter.PermitLimit = 10; limiter.Window = TimeSpan.FromMinutes(1); });
});

var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(origins).WithMethods("GET", "POST", "PUT", "DELETE").WithHeaders("Content-Type").AllowCredentials()));

var app = builder.Build();

IGymRepository store;
try
{
    store = app.Services.GetRequiredService<IGymRepository>();
    if (store is PostgresGymRepository postgres) postgres.CheckConnection();
}
catch (Exception error) when (error is NpgsqlException or TimeoutException or System.Net.Sockets.SocketException)
{
    // Şifre içermeyen sunucu mesajı sorunun yerini gösterir; Memory moduna sessizce geçilmez.
    throw new InvalidOperationException($"Supabase'e bağlanılamadı: {error.Message} README'deki Supabase adımlarını kontrol edin.");
}
if (args.Contains("--ornek-veri"))
{
    if (store.GetMembers().Count > 0 || store.GetPlans().Count > 0) Console.WriteLine("Veritabanında kayıt var; örnek veri eklenmedi.");
    else { SampleData.Fill(store, app.Services.GetRequiredService<GymClock>()); Console.WriteLine("Örnek veri eklendi."); }
    return;
}

if (development)
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("v1/swagger.json", "Forma Spor Salonu API");
        options.DocumentTitle = "Forma API";
        options.DefaultModelsExpandDepth(-1);
        options.DisplayRequestDuration();
        options.HeadContent = SwaggerTheme.Style;
    });
}
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Logger.LogInformation("Veri kaynağı: {Provider}", provider == "Memory" ? "Bellek (örnek veri)" : "Supabase");
app.Run();
