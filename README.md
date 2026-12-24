# Forma Spor Salonu - Yönetici Paneli

React ve Vite ile yazılmış yönetici arayüzü. Önce yandaki `studio-management-api` klasöründeki API'yi başlatın.

```sh
npm ci        # yalnızca ilk kurulumda
npm run dev   # http://localhost:5173
npm test
npm run build
```

- `src/pages/`: ekranlar. Dört yönetim listesi (paket, eğitmen, salon, ders türü) `CatalogPage.jsx` içindedir.
- `src/components/`: yan menü, form, sağdan açılan panel, grafik ve üye arama.
- `src/services/`: API adresleri. Servis fonksiyonları, API'deki işlem adlarını taşır.
- `src/gym.js`: salonun adı. Tarayıcı sekmesindeki ilk başlık `index.html` içindedir.
- API başka adresteyse `.env.local` dosyasına `VITE_API_URL` yazın.

## Kaynak ve katkılar

Gonca Köprülü'nün [studio-management-starter](https://github.com/goncakoprulu/studio-management-starter)
ders projesine dayanır; başlangıç kodu ona aittir. Yönetici paneli tasarımı ve spor salonu ekranları
Arda Sönmez'in bu depodaki çalışmasıdır. API, aynı deponun `main` dalındadır.
