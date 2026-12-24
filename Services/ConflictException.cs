namespace StudioManagement.Services;

// İstek biçimi doğru, ama mevcut kayıtlarla çelişiyor (dolu ders, çakışan salon gibi). HTTP 409 olur.
public class ConflictException(string message) : Exception(message);
