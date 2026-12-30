# Forma Spor Salonu - API

.NET 10 Web API. Üyelik, ödeme, giriş kaydı, ders programı ve rezervasyonları yönetir.
Arayüz, bu deponun `arayuz` dalındadır; bilgisayarda yandaki `studio-management-ui` klasöründe durur.

## Kaynak ve katkılar

Bu depo, Gonca Köprülü'nün
[studio-management-api](https://github.com/goncakoprulu/studio-management-api) ve
[studio-management-starter](https://github.com/goncakoprulu/studio-management-starter)
ders projelerine dayanır; katmanlı mimari ve başlangıç kodu ona aittir. Arda Sönmez'in bu depodaki
çalışması, projeyi üyelik, ödeme, giriş kaydı ve rezervasyon içeren bir spor salonu sistemine dönüştürür.

## Çalıştırma

```sh
dotnet run --launch-profile http
```

API `http://localhost:5050`, Swagger `http://localhost:5050/swagger/index.html` adresinde açılır.
Yerel yönetici hesabı `appsettings.Development.json` dosyasındadır. Swagger'da korumalı
istekleri denemek için önce `POST /api/auth/login` isteğini çalıştırın.

## Veri kaynağı

| Mod | Ne zaman | Kayıtlar |
|---|---|---|
| Memory (varsayılan) | Hesap ve internet gerekmez | API kapanınca örnek veriye döner |
| Postgres | Supabase bağlandıktan sonra | Kalıcıdır |

### Supabase'e bağlama (bir kez)

1. [supabase.com](https://supabase.com) üzerinde boş bir proje açın.
2. **SQL Editor**'da `database/supabase.sql` dosyasının tamamını çalıştırın. Supabase RLS uyarısı
   gösterirse **Run and enable RLS** seçin.
3. **Database Settings > SSL Configuration** bölümünden sertifikayı indirin.
4. Bu klasörde `python3 scripts/supabase_ayarla.py` çalıştırıp soruları yanıtlayın.
   **Connect > Session pooler** ekranındaki host ve proje kodu gerekir.

Betik veritabanı şifresini kendisi üretir ve .NET user-secrets alanına yazar; şifre proje
dosyalarına girmez. Panoya kopyaladığı komutu SQL Editor'da çalıştırın, **Save** ile kaydetmeyin.
Boş veritabanına örnek veri ekler. Sonrasında çalıştırma komutu aynıdır.

```sh
python3 scripts/supabase_ayarla.py --bellek     # örnek veriye dön
python3 scripts/supabase_ayarla.py --supabase   # yeniden Supabase'i kullan
```

## Yapı

| Klasör | Görevi |
|---|---|
| `Program.cs`, `Setup/` | Uygulamayı başlatır: veri kaynağı, giriş, CORS ve Swagger ayarları |
| `Controllers/` | İsteği alır, servisi çağırır, yanıtı döndürür |
| `Services/` | İş kuralları |
| `Repositories/` | Veriyi okur ve yazar |
| `DTOs/` | Gelen istekler (`Requests.cs`) ve giden yanıtlar (`Responses.cs`) |
| `Models/` | Tabloların C# karşılıkları |

`IGymRepository` sözleşmesinin iki uygulaması vardır: `MemoryGymRepository` ve `PostgresGymRepository`.

## İş kuralları

- Üyelik durumu saklanmaz, başlangıç ve bitiş tarihinden hesaplanır.
- Bir üyenin iki üyeliği aynı tarihlere denk gelemez. Ödeme, kalan borcu aşamaz.
- Yalnızca geçerli üyeliği olan üye giriş yapabilir (günde bir kez) ve derse yazılabilir.
- Aynı salon veya eğitmen aynı saatte iki derste olamaz. Kontenjan, salon kapasitesini aşamaz.
- Kullanılan salon, eğitmen ve ders türü silinemez. Üyeler silinmez, arşivlenir.

## Güvenlik

- Giriş dışındaki bütün adresler yönetici oturumu ister; giriş denemesi dakikada 10 ile sınırlıdır.
- Oturum çerezi HttpOnly ve SameSite=Strict'tir.
- Supabase'de tablolar ayrı `gym` şemasındadır, RLS açıktır ve API sınırlı `gym_backend` rolüyle bağlanır.

## Test

```sh
dotnet build && python3 scripts/test_api.py
```

Geçici bir sunucuda örnek veriyle çalışır; 5050'deki API'ye ve Supabase'e dokunmaz.
