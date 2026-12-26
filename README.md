# WhoPlayed

WhoPlayed, rastgele seçilen bir futbolcuyu kariyer ipuçlarından tahmin ettiğin bir oyundur. Sistem oyuncunun adını gizler; yalnızca oynadığı takımlar, tarihler ve istatistikler gösterilir. İsim, harf kutularına yazılarak bulunur.

## Oyun nasıl oynanır?

1. API ve mobil uygulama başlatılır.
2. **Başla** ile yeni bir tur açılır.
3. Takım, tarih ve istatistik ipuçlarına bakılır.
4. İsmin her harfi sırayla yazılır.
5. Doğru harf yeşil olur ve sonraki kutuya geçilir.
6. Yanlış harf kırmızı olur; doğru harf yazılana kadar aynı kutuda kalınır.
7. Tüm harfler doğruysa oyuncunun adı açılır.

## Proje yapısı

Backend, Onion Architecture ve CQRS ile yazılmıştır.

```text
WhoPlayed/                  ASP.NET Core 9 Web API
WhoPlayed.Application/      CQRS sorguları, komutları ve DTO'lar
WhoPlayed.Domain/           Varlıklar, kurallar ve alan servisleri
WhoPlayed.Infrastructure/   Transfermarkt istemcisi ve bellek içi tur deposu
mobile/                     Expo / React Native oyun arayüzü
```

Futbolcu verisi [Transfermarkt API](https://transfermarkt-api.fly.dev) üzerinden alınır. Oyun turları 30 dakika bellekte tutulur.

## Gereksinimler

- .NET 9 SDK
- Node.js 20+
- npm
- İsteğe bağlı: Android emülatörü veya Expo Go

## Çalıştırma

İki ayrı terminal gerekir. Önce API, sonra uygulama başlatılır.

### 1. Backend

```powershell
cd C:\Users\MSI\source\repos\WhoPlayed
dotnet run --project WhoPlayed\WhoPlayed.csproj --launch-profile http
```

- API: [http://localhost:5091](http://localhost:5091)
- Swagger: [http://localhost:5091/swagger](http://localhost:5091/swagger)

### 2. Mobil uygulama

```powershell
cd C:\Users\MSI\source\repos\WhoPlayed\mobile
npm install
npx expo start
```

- Web: `npx expo start --web` → [http://localhost:8081](http://localhost:8081)
- Android emülatör: `npx expo start --android`
- Telefon: Expo Go ile QR kod okutulur

Android emülatör API'ye `http://10.0.2.2:5091` üzerinden bağlanır. Fiziksel telefonda bilgisayarın yerel IP adresi gerekir:

```powershell
$env:EXPO_PUBLIC_API_URL="http://BILGISAYAR_IP:5091"
npx expo start
```

## API uçları

| Metot | Yol | Açıklama |
| --- | --- | --- |
| GET | `/api/game/round` | Rastgele tur başlatır. İsim dönmez; takımlar, istatistikler ve harf kutusu uzunlukları gelir. |
| POST | `/api/game/round/{roundId}/letter` | Sıradaki harfi kontrol eder. |
| POST | `/api/game/round/{roundId}/guess` | Tam isim tahmini gönderir. |
| GET | `/api/players/search?name=` | Oyuncu arar. |
| GET | `/api/players/{id}` | Oyuncu profilini getirir. |
| GET | `/api/players/{id}/career` | Kariyer bilgisini getirir. |
| GET | `/api/players/{id}/stats` | İstatistikleri getirir. |
| GET | `/api/players/{id}/achievements` | Başarıları getirir. |

Harf kontrolü örneği:

```json
{
  "index": 0,
  "letter": "K"
}
```

## Teknolojiler

- ASP.NET Core 9
- Onion Architecture
- CQRS
- Swagger / OpenAPI
- Expo SDK 58
- React Native
- TypeScript
