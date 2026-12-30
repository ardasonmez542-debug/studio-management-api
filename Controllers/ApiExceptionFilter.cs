using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Npgsql;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Servislerin fırlattığı hataları tek yerde HTTP yanıtına çevirir; controller'larda try/catch gerekmez.
public class ApiExceptionFilter(ILogger<ApiExceptionFilter> logger) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var error = context.Exception;
        var problem = error switch
        {
            ValidationException => Problem(400, "Giriş geçersiz.", error.Message),
            KeyNotFoundException => Problem(404, "Kayıt bulunamadı.", error.Message),
            ConflictException => Problem(409, "İşlem yapılamadı.", error.Message),
            // PostgreSQL kodları - 23503: kayıt başka yerde kullanılıyor, 23505: aynı kayıt var.
            PostgresException { SqlState: "23503" or "23505" } =>
                Problem(409, "İşlem yapılamadı.", "Bu kayıt başka bir kayıtla bağlantılı veya zaten var."),
            NpgsqlException => Problem(503, "Veritabanı işlemi tamamlanamadı.", "Supabase bağlantısını kontrol edin."),
            _ => null
        };
        if (problem is null) return;

        if (problem.Status == 503) logger.LogError(error, "Veritabanı hatası");
        context.Result = new ObjectResult(problem) { StatusCode = problem.Status };
        context.ExceptionHandled = true;
    }

    private static ProblemDetails Problem(int status, string title, string detail)
    {
        return new ProblemDetails { Status = status, Title = title, Detail = detail };
    }
}
