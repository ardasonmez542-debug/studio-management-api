# Test sonuçları

Tarih: 21 Aralık 2026 · Ortam: macOS, .NET SDK 10.0.401 · Temel sürüm: `ff08cbf`

| Kontrol | Sonuç |
|---|---|
| `dotnet restore --locked-mode` ve `dotnet build` | Başarılı, 0 uyarı, 0 hata |
| `python3 scripts/verify_mac.py` | 85 kontrol geçti, 0 kaldı |
| Bilinen güvenlik açığı olan NuGet paketi (GitHub sürümü) | Yok |
| Bağlantısız Postgres, geçersiz sağlayıcı, public + Postgres | Üçünde de uygulama açıklayıcı hatayla durdu |

`verify_mac.py` Memory modunda 21 işlemin tamamını, 400/404 yanıtlarını, CORS'u,
Swagger'ı, eşzamanlı üye eklemeyi ve Production ortamındaki public sınırı dener.

## Bu ortamda çalıştırılmayanlar

- PostgreSQL modu ve kalıcılık (`scripts/verify-postgres.ps1`): PowerShell ve PostgreSQL imajı yoktu.
- Docker imajının derlenmesi; canlı Render ve Supabase.
- React arayüzü tarayıcıda: Node.js kurulu değildi. Servis dosyalarındaki adresler
  ve gövdeler API ile okunarak karşılaştırıldı.
