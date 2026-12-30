# Forma Spor Salonu - Yönetici Paneli

React ve Vite ile yazılmış yönetici arayüzü. Önce yandaki `studio-management-api` klasöründeki API'yi başlatın.

```sh
npm ci        # yalnızca ilk kurulumda
npm run dev   # http://localhost:5173
npm test
npm run build
```

- `src/App.jsx`: giriş denetimi, menü ve adrese göre sayfa seçimi.
- `src/pages/`: ekranlar. Dört yönetim listesi (paket, eğitmen, salon, ders türü) `CatalogPage.jsx` ile gösterilir, farkları `catalogs.jsx` içindedir.
- `src/components/`: ortak parçalar; üye ve ders parçaları `member/` ve `session/` klasörlerindedir.
- `src/services/`: API adresleri. Servis fonksiyonları, API'deki işlem adlarını taşır.
- `src/hooks/useResource.js`: veriyi getirir; yükleniyor ve hata durumlarını tutar.
- `src/api.js`: isteği gönderir. `src/format.js`: tarih, para ve arama yardımcıları.
- `src/gym.js`: salonun adı. Tarayıcı sekmesindeki ilk başlık `index.html` içindedir.
- API başka adresteyse `.env.local` dosyasına `VITE_API_URL` yazın.

## Kaynak ve katkılar

Gonca Köprülü'nün [studio-management-starter](https://github.com/goncakoprulu/studio-management-starter)
ders projesine dayanır; başlangıç kodu ona aittir. Yönetici paneli tasarımı ve spor salonu ekranları
Arda Sönmez'in bu depodaki çalışmasıdır. API, aynı deponun `main` dalındadır.
