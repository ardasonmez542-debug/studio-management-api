# Sunum Rehberi - Forma Spor Salonu

## Tek cümleyle
Bir spor salonunun üyelik, ödeme, giriş ve ders işlemlerini tek panelden yürüten; React arayüzü, .NET 10 API'si ve PostgreSQL (Supabase) desteği olan yönetim sistemi.

## Demo sırası (yaklaşık 6 dakika)
1. **Giriş:** Önce yanlış şifre gir, uyarıyı göster. Sonra doğru şifreyle gir.
2. **Genel Bakış:** Aktif üye, bugünkü giriş, tahsilat ve bekleyen ödeme. Grafiklerin üzerine gel.
3. **Yeni üye:** "Sunum Üyesi" ekle. Kayıttan sonra üyenin sayfası açılır.
   **Canlı veri:** Supabase'de `forma` projesinin **Table Editor > gym > members** tablosunu aç ve yenile düğmesine bas; yeni üye tabloda görünür.
4. **Paket sat:** Aylık paketi seç, 500 TL al. Kalan borcun formda hesaplandığını göster. Sonra **Ödeme al** ile borcu kapat.
5. **Giriş kaydet:** Bir kez kaydet, ikinci denemede sistemin engellediğini göster.
6. **Ders Programı:** Bir derse tıkla, üyeyi ekle; doluluk artar. Aynı saat ve salona yeni ders eklemeyi dene, çakışma uyarısını göster.
7. **Genel Bakış'a dön:** Sayıların değiştiğini göster.

## Sunumdan önce
- Supabase, bir hafta az kullanılan ücretsiz projeyi duraklatabilir. Sunumdan bir gün önce paneli aç; açılmıyorsa Supabase'de `forma` projesini **Resume project** ile geri aç.
- İnternet yoksa veya yavaşsa: `python3 scripts/supabase_ayarla.py --bellek`, sonra API'yi yeniden başlat. Panel örnek veriyle, internetsiz çalışır. Geri dönmek için `--supabase` yaz.
- Şifre içeren SQL komutunu veya yönetici şifresini ekranda açık bırakma.

## Mimari
Tarayıcı (React) > Controller > Service (iş kuralları) > Repository > Bellek veya Supabase PostgreSQL

## Kodu anlatırken
Tek bir işlemi baştan sona izle. **Paket satma** örneği, sırayla açılacak dosyalar:

| Sıra | Dosya | Ne söyle |
|---|---|---|
| 1 | `src/components/member/SellForm.jsx` (arayüz) | Formdaki alanlar burada. Kaydet'e basınca `sellMembership` çağrılır. |
| 2 | `src/services/member.service.js` (arayüz) | API adresleri burada. İstek `POST /api/members/sellMembership/{id}` adresine gider. |
| 3 | `Controllers/MembersController.cs` | `SellMembership` isteği alır ve işi servise bırakır. |
| 4 | `Services/MembershipService.cs` | `Sell` kuralları denetler: üye arşivde mi, paket satışta mı, tarihler çakışıyor mu, tutar doğru mu? |
| 5 | `Repositories/PostgresGymRepository.cs` | `AddMembership` üyeliği ve ödemeyi birlikte kaydeder; biri olmazsa ikisi de kaydedilmez. |

Sorulursa açılacak diğer yerler:
- **Uygulama nasıl başlıyor?** `Program.cs`: beş numaralı adım.
- **Üyelik durumu nasıl bulunuyor?** `Services/MemberService.cs` içindeki `GetStatus`: dört satır.
- **Çakışma nasıl engelleniyor?** `Services/SessionService.cs` içindeki `CheckNoConflict`.
- **Hatalar nasıl gösteriliyor?** Servis hata fırlatır, `Controllers/ApiExceptionFilter.cs` onu 400, 404 veya 409 yanıtına çevirir, panel mesajı gösterir.
- **Giriş nasıl korunuyor?** `Setup/LoginSetup.cs`: çerez ayarları ve dakikada 10 deneme sınırı.
- **React veriyi nasıl alıyor?** `src/hooks/useResource.js`: yükleniyor, hata ve veri durumlarını tutar.

## Gelebilecek sorular
- **Neden iki veri kaynağı var?** İkisi de aynı `IGymRepository` sözleşmesini uygular. Servisler değişmeden veri kaynağı değişir; sunumda internet olmasa da çalışır.
- **Veri gerçekten Supabase'e gidiyor mu?** Evet. Panel API'ye istek atar, API kaydı aynı anda PostgreSQL'e yazar. Tabloda yenileyince görünür; API kapanıp açılsa da kayıt kalır.
- **Şifreler nerede?** Supabase şifresi .NET user-secrets alanındadır, kodda yoktur. Yerel yönetici şifresi yalnızca geliştirme ayarındadır.
- **React neden doğrudan Supabase'e bağlanmıyor?** Kurallar API'de denetlenir. Tarayıcıya veritabanı yetkisi verilmez.
- **Üyelik süresi dolunca ne olur?** Durum tarihten hesaplandığı için kendiliğinden "Süresi doldu" olur; zamanlanmış iş gerekmez.
- **Aynı anda iki kişi son yeri alırsa?** Sistem tek yöneticiye göre tasarlandı. Kontenjan, ekleme sorgusunun içinde de denetlenir.

## Bilinen sınırlar
Tek yönetici hesabı var; üyeler kendileri giriş yapamaz. Gerçek kart tahsilatı yok, ödemeler elle kaydedilir. Üyelik dondurma yok.
