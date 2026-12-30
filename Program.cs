// API'nin başlangıç noktası: önce parçalar hazırlanır, sonra uygulama çalıştırılır.
// Her adımın ayrıntısı Setup klasöründeki aynı konulu dosyadadır.
using StudioManagement.Services;
using StudioManagement.Setup;

var builder = WebApplication.CreateBuilder(args);

// 1. Veri kaynağı: örnek veri (Memory) veya Supabase (Postgres)
builder.AddStorage();

// 2. İş kuralları
builder.Services.AddScoped<MemberService>();
builder.Services.AddScoped<MembershipService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<CheckInService>();
builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<DashboardService>();

// 3. Yönetici girişi ve React panelinin erişim izni
builder.AddAdminLogin();
builder.AddReactAccess();

// 4. Adresler (controller'lar) ve Swagger sayfası
builder.AddGymControllers();
builder.AddGymSwagger();

var app = builder.Build();

app.CheckStorage();
if (args.Contains("--ornek-veri"))
{
    app.AddSampleData();
    return;
}

// 5. Gelen her istek sırayla bu adımlardan geçer
if (app.Environment.IsDevelopment()) app.UseGymSwagger();
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
