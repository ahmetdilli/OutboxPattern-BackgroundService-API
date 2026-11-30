# Outbox Pattern ile BackgroundService

Bu proje, sipariş kaydı oluşturulduktan sonra müşteriye onay e-postası gönderme işlemini **Transactional Outbox Pattern** yaklaşımıyla örnekler. Sipariş ve gönderilecek mesaj kaydı aynı SQL Server transaction'ı ile oluşturulur; `BackgroundService` daha sonra outbox kayıtlarını işler ve e-posta gönderimini denetler.

## Mimari ve Katmanlar

Proje katmanlı mimari kullanır ve bağımlılıklar aşağıdaki yöndedir:

```text
API
 ├── Controllers
 └── Mapster DTO eşlemeleri
          │
          ▼
Application
 ├── IOrderRepository
 └── DTO tanımları
          │
          ▼
Domain
 ├── Order
 └── OutboxOrder
          │
          ▼
Infrastructure
 ├── OutboxPatternDbContext
 ├── OrderRepository
 ├── ServiceRegistration
 └── OrderOutboxBackgroundService
```

### API Katmanı

`OutboxPattern.BackgroundService.API` uygulamanın giriş noktasıdır.

- ASP.NET Core Web API sağlayır.
- `OrderController` üzerinden sipariş oluşturma ve listeleme uçlarını sunar.
- `Program.cs` içinde repository, infrastructure servisleri, SQL Server DbContext, FluentEmail ve hosted service kaydedilir.
- Scalar/OpenAPI yapılandırması içerir.
- Mapster ile `CreateOrderDto` nesnesini `Order` entity'sine dönüştürür.

Temel uçlar:

| HTTP | Adres | Açıklama |
|---|---|---|
| `GET` | `/api/Order/all` | Tüm siparişleri listeler |
| `POST` | `/api/Order/add` | Yeni sipariş ve ilgili outbox kaydı oluşturur |

Örnek istek gövdesi:

```json
{
  "productName": "Laptop",
  "price": 35000,
  "quantity": 1,
  "customerEmail": "customer@example.com"
}
```

### Application Katmanı

`OutboxPattern.BackgroundService.Application` domain varlıklarına bağımlı uygulama sözleşmelerini içerir.

- `IOrderRepository`: sipariş ekleme ve listeleme işlemlerinin soyutlamasıdır.
- `Dtos`: API tarafında kullanılan veri taşıma nesnelerini içerir.

Katman, altyapıdan bağımsız kalmak için Entity Framework ve SMTP gibi somut teknolojilere doğrudan bağımlı değildir.

### Domain Katmanı

`OutboxPattern.BackgroundService.Domain` iş modelinin çekirdek entitylerini içerir.

- `Order`: `ProductName`, `Price`, `Quantity` ve `CustomerEmail` bilgilerini tutar.
- `OutboxOrder`: hangi sipariş için mesaj gönderileceğini, gönderimin tamamlanma durumunu, hata bilgilerini, deneme sayısını ve tarihlerini tutar.

Domain katmanı dış bir paket bağımlılığı içermez.

### Infrastructure Katmanı

`OutboxPattern.Infrastructure` veritabanı ve e-posta işlemlerinin somut uygulamasıdır.

- `OutboxPatternDbContext`: `Order` ve `OutboxOrder` DbSet'lerini tanımlar.
- `OrderRepository`: sipariş eklerken aynı anda ilgili `OutboxOrder` kaydını da oluşturur ve tek işlemde kaydeder.
- `ServiceRegistration`: SQL Server, FluentEmail/SMTP ve hosted service kayıtlarını yapar.
- `OrderOutboxBackgroundService`: outbox kayıtlarını periyodik olarak tarayıp e-posta gönderimini gerçekleştirir.

## BackgroundService Akışı

`OrderOutboxBackgroundService`, `BackgroundService` türetir ve uygulama çalıştığı sürece `ExecuteAsync` metodunu çalıştırır.

1. Bir DI scope oluşturulur.
2. `OutboxPatternDbContext` ve `IFluentEmail` servisleri çözümlenir.
3. `IsCompleted` alanı `false` olan kayıtlar oluşturulma tarihine göre çekilir.
4. Her kayıt için:
   - İlgili `Order` kaydı bulunur.
   - FluentEmail ile localhost:25 adresindeki SMTP sunucusuna e-posta gönderilir.
   - Gönderim başarılıysa kayıt tamamlanır ve başarı mesajı yazılır.
   - Gönderim başarısız olursa `TryCount` artırılır.
5. `TryCount` 3'e ulaştığında kayıt tamamlanmış olarak işaretlenir ve tekrar deneme yapmaz.
6. Kayıtlar ve kayıtlar arası bekleme işlemleri için 10 saniyelik gecikmeler kullanılır.

Bu ayrım sayesinde işlem veritabanına kaydedildikten sonra SMTP veya ağ hattı geçici olarak çalışmıyorsa gönderim e-postanın kaybolması yerine sonraki worker döngülerinde yeniden denenir.

## Proje NuGet Paketleri

### API

| Paket | Kullanım |
|---|---|
| `Mapster` 10.0.14 | Entity ve DTO nesneleri arasında nesne eşleme |
| `Microsoft.AspNetCore.OpenApi` 10.0.15 | OpenAPI belgesi oluşturma |
| `Scalar.AspNetCore` 3.3.0 | Geliştirme ortamında API dokümantasyon arayüzü |
| `Microsoft.EntityFrameworkCore.Tools` 10.0.15 | EF Core migration araçları |

### Infrastructure

| Paket | Kullanım |
|---|---|
| `FluentEmail.Smtp` 3.0.2 | SMTP üzerinden e-posta gönderimi |
| `Microsoft.EntityFrameworkCore.SqlServer` 10.0.15 | SQL Server ve EF Core entegrasyonu |
| `Microsoft.EntityFrameworkCore.Tools` 10.0.15 | Migration oluşturma ve uygulama |
| `Microsoft.Extensions.Hosting.Abstractions` 11.0.0 | `BackgroundService` ve hosting soyutlamaları |

### Application

| Paket | Kullanım |
|---|---|
| `Microsoft.Extensions.Hosting.Abstractions` 11.0.0 | Uygulama katmanındaki hosting soyutlamaları |

> API, Application ve Infrastructure projeleri `.NET 10.0` ile derlenir. Domain katmanı da `.NET 10.0` hedefler.

## Gereksinimler

- .NET 10 SDK
- SQL Server / SQL Server Express
- Windows hosting için SSMS (isteğe bağlı)
- SMTP4Dev

## Kurulum

### 1. Bağımlılıkları ve çözümü açma

Çözüm dosyası: `OutboxPattern.BackgroundService.slnx`

Visual Studio 2026 veya .NET CLI ile projeyi açıp çalıştırabilirsiniz.

### 2. SQL Server bağlantısını ayarlama

`OutboxPattern.BackgroundService.API/appsettings.json` içindeki `SqlServer` bağlantı adresini kendi SQL Server örneğinize göre düzenleyin:

```json
"ConnectionStrings": {
  "SqlServer": "Server=localhost\\SQLEXPRESS;Database=OutboxPatternDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Varsayılan örnekte SQL Server Express kullanılmakta ve `OutboxPatternDB` veritabanı hedeflenmektedir.

### 3. Entity Framework Migration Adımları

Visual Studio **Package Manager Console** içinde varsayılan projenin Infrastructure olması şart değildir; aşağıdaki komutlarda StartupProject ve Project seçenekleri verilmiştir:

```powershell
Add-Migration OutboxPatternMig `
  -Project OutboxPattern.Infrastructure `
  -StartupProject OutboxPattern.BackgroundService.API

Update-Database OutboxPatternMig `
  -Project OutboxPattern.Infrastructure `
  -StartupProject OutboxPattern.BackgroundService.API
```

İlk migration oluşturulduktan sonra veritabanı şeması için yalnızca aşağıdaki komut da kullanılabilir:

```powershell
Update-Database `
  -Project OutboxPattern.Infrastructure `
  -StartupProject OutboxPattern.BackgroundService.API
```

### 4. SMTP4Dev Kurulumu

SMTP4Dev yerel geliştirme SMTP sunucusu olarak kullanılır. PowerShell'i açın ve kurulumu gerçekleştirin:

```powershell
dotnet tool install -g Rnwood.Smtp4dev
smtp4dev
http://localhost:5000/ ayağa kalkar
```

Varsayılan SMTP adresi `localhost:25` olarak yapılandırılmıştır. SMTP4Dev arayüzünden uygulamanın gönderdiği e-postaları görüntüleyebilirsiniz.

## Uygulamayı Çalıştırma

API projesini Visual Studio üzerinden `OutboxPattern.BackgroundService.API` startup projesi olarak veya .NET CLI ile çalıştırın:

```powershell
dotnet run --project OutboxPattern.BackgroundService.API
```

Ardından POST isteği göndererek outbox akışını tetikleyebilirsiniz:

```powershell
Invoke-RestMethod `
  -Uri "https://localhost:<port>/api/Order/add" `
  -Method Post `
  -ContentType "application/json" `
  -Body '{"productName":"Laptop","price":35000,"quantity":1,"customerEmail":"customer@example.com"}'
```

BackgroundService yaklaşık 10 saniyelik döngülerle kayıtları kontrol eder ve gönderim sonucunu outbox tablosuna yazar.
