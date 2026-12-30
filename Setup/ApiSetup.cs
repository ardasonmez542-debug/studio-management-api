using Microsoft.AspNetCore.Mvc;
using StudioManagement.Controllers;

namespace StudioManagement.Setup;

// Controller'ları, hata yanıtlarını ve Swagger sayfasını ayarlar.
public static class ApiSetup
{
    public static void AddGymControllers(this WebApplicationBuilder builder)
    {
        builder.Services
            .AddControllers(options => options.Filters.Add<ApiExceptionFilter>())
            .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = InvalidRequest);
    }

    public static void AddGymSwagger(this WebApplicationBuilder builder)
    {
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options => options.SwaggerDoc("v1", new()
        {
            Title = "Forma Spor Salonu API",
            Version = "v1",
            Description = "Önce **0. Yönetici Girişi > login** isteğini çalıştırın; oturum açılınca diğer bütün istekler çalışır."
        }));
    }

    public static void UseGymSwagger(this WebApplication app)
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

    // İstekteki alanlar kurallara uymuyorsa (Requests.cs) 400 ve alan hataları döner.
    private static BadRequestObjectResult InvalidRequest(ActionContext context)
    {
        var problem = new ValidationProblemDetails(context.ModelState)
        {
            Status = 400,
            Title = "Giriş geçersiz. Alanları kontrol edin."
        };
        return new BadRequestObjectResult(problem);
    }
}
