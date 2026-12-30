using System.ComponentModel.DataAnnotations;

namespace StudioManagement.DTOs;

// Panelden gelen istekler. Köşeli parantezdeki kurallar, controller çalışmadan önce denetlenir.

public class LoginRequest
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [StringLength(100)]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [StringLength(200)]
    public string Password { get; set; } = "";
}

public class MemberRequest
{
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ad soyad 2-100 karakter olmalıdır.")]
    public string Name { get; set; } = "";

    [RegularExpression(@"^[0-9+() ]{7,20}$", ErrorMessage = "Telefon 7-20 karakter olmalı; rakam, boşluk, + ve parantez içerebilir.")]
    public string? Phone { get; set; }

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
    [StringLength(150, ErrorMessage = "E-posta en fazla 150 karakter olabilir.")]
    public string? Email { get; set; }

    [StringLength(500, ErrorMessage = "Not en fazla 500 karakter olabilir.")]
    public string? Notes { get; set; }
}

public class ActiveRequest
{
    [Required(ErrorMessage = "isActive alanı zorunludur.")]
    public bool? IsActive { get; set; }
}

public class PlanRequest
{
    [Required(ErrorMessage = "Paket adı zorunludur.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Paket adı 2-60 karakter olmalıdır.")]
    public string Name { get; set; } = "";

    [Range(1, 36, ErrorMessage = "Süre 1-36 ay olmalıdır.")]
    public int Months { get; set; }

    [Range(typeof(decimal), "1", "1000000", ParseLimitsInInvariantCulture = true, ErrorMessage = "Fiyat 1-1000000 arasında olmalıdır.")]
    public decimal Price { get; set; }
}

public class MembershipRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Bir paket seçin.")]
    public int PlanId { get; set; }

    [Required(ErrorMessage = "Başlangıç tarihi zorunludur.")]
    public DateOnly? StartsOn { get; set; }

    [Range(typeof(decimal), "0", "1000000", ParseLimitsInInvariantCulture = true, ErrorMessage = "Alınan tutar 0 veya daha büyük olmalıdır.")]
    public decimal PaidNow { get; set; }

    public string Method { get; set; } = "Nakit";
}

public class PaymentRequest
{
    [Range(typeof(decimal), "0.01", "1000000", ParseLimitsInInvariantCulture = true, ErrorMessage = "Tutar sıfırdan büyük olmalıdır.")]
    public decimal Amount { get; set; }

    public string Method { get; set; } = "Nakit";
}

public class MemberIdRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Bir üye seçin.")]
    public int MemberId { get; set; }
}

public class SessionRequest
{
    [Required(ErrorMessage = "Tarih zorunludur.")]
    public DateOnly? Date { get; set; }

    [Required(ErrorMessage = "Saat zorunludur.")]
    [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "Saat SS:DD biçiminde olmalıdır; örnek: 18:30.")]
    public string Time { get; set; } = "";

    [Range(15, 240, ErrorMessage = "Süre 15-240 dakika olmalıdır.")]
    public int DurationMinutes { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Bir ders türü seçin.")]
    public int ClassTypeId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Bir salon seçin.")]
    public int RoomId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Bir eğitmen seçin.")]
    public int TrainerId { get; set; }

    [Range(1, 500, ErrorMessage = "Kontenjan 1-500 arasında olmalıdır.")]
    public int Capacity { get; set; }
}

public class RoomRequest
{
    [Required(ErrorMessage = "Salon adı zorunludur.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Salon adı 2-60 karakter olmalıdır.")]
    public string Name { get; set; } = "";

    [Range(1, 500, ErrorMessage = "Kapasite 1-500 arasında olmalıdır.")]
    public int Capacity { get; set; }
}

public class TrainerRequest
{
    [Required(ErrorMessage = "Eğitmen adı zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Eğitmen adı 2-100 karakter olmalıdır.")]
    public string Name { get; set; } = "";

    [StringLength(100, ErrorMessage = "Uzmanlık en fazla 100 karakter olabilir.")]
    public string? Specialty { get; set; }

    [RegularExpression(@"^[0-9+() ]{7,20}$", ErrorMessage = "Telefon 7-20 karakter olmalıdır.")]
    public string? Phone { get; set; }
}

public class ClassTypeRequest
{
    [Required(ErrorMessage = "Ders adı zorunludur.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Ders adı 2-60 karakter olmalıdır.")]
    public string Name { get; set; } = "";
}
