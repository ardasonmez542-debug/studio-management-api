# Studio Management API: sunum raporu

## Tek cümlede proje

Bir pilates/yoga stüdyosunun salon, eğitmen, ders programı, üye ve aidat
bilgilerini yöneten, React paneline JSON sunan .NET 10 Web API.

## Mimari

`HTTP isteği → Controller → Service → Repository → bellek veya PostgreSQL`

| Katman | Görevi |
|---|---|
| Controllers | İsteği alır, servise iletir, HTTP durum kodunu döndürür |
| Services | İş kuralları ve doğrulama |
| Repositories | Veriyi okur ve yazar; Memory ve Postgres aynı arayüzü uygular |
| Models / DTOs | Veri kayıtları / dışarıya açılan JSON sözleşmesi |

Toplam 21 işlem var: özet 1, salon 1, ders türü 1, eğitmen 3, oturum 5, üye 10.

## Demo (yaklaşık 5 dakika)

Sunumdan hemen önce API'yi yeniden başlatın; Memory modu örnek veriye döner.

    dotnet run --launch-profile http

Swagger: http://localhost:5050/swagger/index.html

1. `GET /api/dashboard/getDashboardSummary`: 3 salon, 12 üye, 4 eğitmen.
2. `POST /api/members/createMember`, gövde `{"name":"Sunum Üyesi"}`: 201 ve `id: 13`.
3. Özeti yeniden çağırın: üye sayısı 13. Sayılar kayıtlardan hesaplanıyor.
4. `PUT /api/members/updateMemberLessons/13`, gövde `{"lessonTypeIds":[1,3]}`: Reformer ve Yoga.
5. `PUT /api/members/updateMemberMonthlyFee/13`, gövde `{"monthlyFee":2200}`.
6. `GET /api/members/getMemberDue/13/2026-12`: tutar 2200, `isPaid: false`, `isRecorded: false`.
7. `PUT /api/members/updateMemberDue/13/2026-12`, gövde `{"amount":2200,"isPaid":true}`: ödendi.
8. Hata örneği: `POST /api/members/createMember`, gövde `{"name":" "}`: 400 ve Türkçe mesaj.
9. `GET /api/members/getMemberById/999`: 404.

## Gelebilecek sorular

**Neden Repository arayüzü var?** Servisler verinin nereden geldiğini bilmez.
Bellekten PostgreSQL'e geçmek için yalnızca `Storage:Provider` ayarı değişir.

**Neden Model ve DTO ayrı?** Model verinin iç yapısıdır, DTO dışarıya verilen
sözleşmedir. Örneğin üye listesi aylık aidatı dışarı vermez.

**Neden Memory repository Singleton, servisler Scoped?** Bellekteki verinin bütün
isteklerde ortak olması gerekir; servisler ise her istek için yeniden oluşturulur.

**Aynı anda iki istek gelirse?** Bellek modunda `lock`, Postgres'te ders
değişikliğinde transaction ve satır kilidi kullanılır.

**SQL injection?** Bütün SQL değerleri parametre olarak gönderilir.

**Hatalar nasıl yönetiliyor?** `ApiExceptionFilter` geçersiz girişi 400,
bulunamayan kaydı 404, veritabanı hatasını 503 yapar.

**Giriş sistemi var mı?** Hayır. Tam API yalnızca yerelde çalışır; Production'da
sadece özet ve bugünkü program okunur, diğer her adres 404 döner.

**Aynı salona aynı saatte iki ders yazılabilir mi?** Evet, denendi ve kabul ediliyor.
Çakışma, süre ve kapasite kuralları README'de kapsam dışı bırakılmıştır.
Doğal bir sonraki geliştirme adımıdır.

## Bilinen sınırlar

- Memory modunda API yeniden başlayınca değişiklikler silinir.
- Silme (DELETE), rapor ekranı, giriş sistemi ve gerçek ödeme yoktur.
- PostgreSQL modu bu Mac'te denenmedi; ayrıntı `TEST-RESULTS.md` dosyasında.
