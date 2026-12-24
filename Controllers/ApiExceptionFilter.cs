using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Npgsql;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// İş kuralı ve veritabanı hatalarını anlaşılır HTTP yanıtlarına çevirir.
public class ApiExceptionFilter(ILogger<ApiExceptionFilter> logger) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var (status, title, detail) = context.Exception switch
        {
            ValidationException error => (400, "Giriş geçersiz.", error.Message),
            KeyNotFoundException error => (404, "Kayıt bulunamadı.", error.Message),
            ConflictException error => (409, "İşlem yapılamadı.", error.Message),
            // 23503: kayıt başka yerde kullanılıyor, 23505: aynı kayıt var.
            PostgresException { SqlState: "23503" or "23505" } => (409, "İşlem yapılamadı.", "Bu kayıt başka bir kayıtla bağlantılı veya zaten var."),
            NpgsqlException => (503, "Veritabanı işlemi tamamlanamadı.", "Supabase bağlantısını kontrol edin."),
            _ => (0, "", "")
        };
        if (status == 0) return;
        if (status == 503) logger.LogError(context.Exception, "Veritabanı hatası");
        context.Result = new ObjectResult(new ProblemDetails { Status = status, Title = title, Detail = detail }) { StatusCode = status };
        context.ExceptionHandled = true;
    }
}
