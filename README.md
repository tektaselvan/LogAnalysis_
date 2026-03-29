# 📊 Log Analysis API

**.NET 9 Web API** ile geliştirilmiş, **Clean Architecture** prensiplerine dayanan kapsamlı bir log analiz sistemi. Nginx, Apache, IIS, JSON ve Serilog formatlarındaki logları parse ederek analiz eden, anomali tespit eden ve alarm üreten bu sistem; gerçek zamanlı log akışı, arka plan iş yönetimi ve MSSQL tabanlı kalıcı depolama özellikleri sunar.

---

## 🏛️ Mimari

Bu proje **Clean Architecture** (Temiz Mimari) prensiplerine göre tasarlanmıştır. Bağımlılıklar yalnızca içe doğru akar; dış katmanlar iç katmanlara bağımlıyken, iç katmanlar dış katmanlardan tamamen bağımsızdır.

```
┌─────────────────────────────────────────┐
│           API (Sunum Katmanı)           │  ← Controller, Middleware, SignalR
├─────────────────────────────────────────┤
│         Infrastructure (Altyapı)        │  ← EF Core, Repository, Parser, Cache
├─────────────────────────────────────────┤
│          Application (Uygulama)         │  ← CQRS, MediatR, FluentValidation
├─────────────────────────────────────────┤
│            Domain (Alan Modeli)         │  ← Entity, ValueObject, DomainEvent
└─────────────────────────────────────────┘
```

### Katmanların Sorumlulukları

**Domain Katmanı**, projenin çekirdeğidir. `LogEntry`, `LogSource`, `LogAlert` ve `LogAnalysisResult` gibi iş nesnelerini, `LogLevel`, `AlertSeverity` gibi enum'ları ve domain event'lerini barındırır. Hiçbir dış kütüphaneye bağımlılığı yoktur.

**Application Katmanı**, iş akışlarını yönetir. CQRS pattern'i ile komut (Command) ve sorgu (Query) operasyonları birbirinden ayrılmıştır. MediatR pipeline'ı üzerinden çalışan validasyon, loglama ve performans behavior'ları bu katmanda tanımlıdır.

**Infrastructure Katmanı**, teknik detayları içerir. Entity Framework Core ile MSSQL erişimi, Redis cache, Hangfire background job'ları ve farklı log formatlarını parse eden parser'lar bu katmanda yer alır.

**API Katmanı**, dış dünyaya açılan kapıdır. RESTful endpoint'ler, global hata yönetimi middleware'i, JWT authentication ve SignalR hub bu katmanda bulunur.

---

## ✨ Özellikler

### Log Yönetimi
- Nginx, Apache, IIS, JSON ve Serilog formatlarında log dosyası parse etme
- Tek tek log kaydı oluşturma veya toplu (bulk) import
- IP adresi, istek yolu, HTTP durum kodu ve yanıt süresi takibi
- Keyword, log seviyesi, kaynak ve tarih aralığına göre arama ve filtreleme

### Analiz ve Raporlama
- Belirlenen zaman aralığı için kapsamlı log analizi çalıştırma
- Hata özeti: En sık karşılaşılan hataların gruplanması ve sayılması
- İstatistikler: Toplam log sayısı, hata oranı, ortalama yanıt süresi
- Anomali tespiti: Hata spikeleri ve yavaş istek kümelerinin otomatik tespiti

### Alarm Sistemi
- Regex tabanlı pattern matching ile alarm kuralı tanımlama
- Eşik değeri (threshold) ve zaman penceresi (time window) konfigürasyonu
- Düşük, Orta, Yüksek ve Kritik alarm seviyeleri
- Arka planda otomatik alarm kontrolü

### Gerçek Zamanlı İzleme
- SignalR ile canlı log akışı
- Kaynak bazında gruplama ile seçici izleme

### Arka Plan İşleri (Hangfire)
- Her 5 dakikada bir otomatik log toplama (ingestion)
- Her dakika alarm koşullarının kontrol edilmesi
- Her gece saat 02:00'de eski logların temizlenmesi (varsayılan: 90 gün)

---

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler

- .NET 9 SDK
- Microsoft SQL Server (LocalDB, Express veya tam sürüm)
- Redis (opsiyonel — yoksa otomatik olarak in-memory cache kullanılır)

### 1. Projeyi İndirin

```bash
git clone https://github.com/kullanici/LogAnalysis.git
cd LogAnalysis
```

### 2. Solution'a Projeleri Ekleyin

```bash
dotnet sln add src\LogAnalysis.Domain\LogAnalysis.Domain.csproj
dotnet sln add src\LogAnalysis.Application\LogAnalysis.Application.csproj
dotnet sln add src\LogAnalysis.Infrastructure\LogAnalysis.Infrastructure.csproj
dotnet sln add src\LogAnalysis.API\LogAnalysis.API.csproj
dotnet sln add tests\LogAnalysis.Domain.Tests\LogAnalysis.Domain.Tests.csproj
dotnet sln add tests\LogAnalysis.Application.Tests\LogAnalysis.Application.Tests.csproj
dotnet sln add tests\LogAnalysis.Infrastructure.Tests\LogAnalysis.Infrastructure.Tests.csproj
```

### 3. Bağlantı Dizesini Yapılandırın

`src/LogAnalysis.API/appsettings.json` dosyasını açıp `DefaultConnection` değerini kendi MSSQL sunucunuza göre düzenleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=LogAnalysisDb;Trusted_Connection=True;TrustServerCertificate=True;",
    "Redis": "localhost:6379"
  }
}
```

Windows Authentication yerine SQL Server Authentication kullanıyorsanız:

```json
"DefaultConnection": "Server=localhost;Database=LogAnalysisDb;User Id=sa;Password=SifreNiz;TrustServerCertificate=True;"
```

### 4. Veritabanını Oluşturun

```bash
dotnet ef migrations add InitialCreate --project src\LogAnalysis.Infrastructure --startup-project src\LogAnalysis.API
dotnet ef database update --project src\LogAnalysis.Infrastructure --startup-project src\LogAnalysis.API
```

### 5. Uygulamayı Çalıştırın

```bash
dotnet run --project src\LogAnalysis.API
```

Uygulama başladıktan sonra aşağıdaki adreslere erişebilirsiniz:

| Adres | Açıklama |
|-------|----------|
| `https://localhost:PORT/swagger` | Swagger API Dokümantasyonu |
| `https://localhost:PORT/hangfire` | Hangfire Dashboard |
| `wss://localhost:PORT/hubs/logs` | SignalR Log Stream |

---

## 🐳 Docker ile Çalıştırma

MSSQL ve Redis dahil tüm bileşenleri Docker üzerinde ayağa kaldırmak için:

```bash
cd docker
docker-compose up -d
```

Bu komut üç container başlatır: API sunucusu, PostgreSQL veritabanı ve Redis önbelleği. API `http://localhost:5000` adresinden erişilebilir olur.

---

## 📡 API Endpoint'leri

### Log Kayıtları (`/api/logentries`)

| Method | Endpoint | Açıklama |
|--------|----------|----------|
| `GET` | `/api/logentries` | Sayfalandırılmış log listesi |
| `GET` | `/api/logentries/{id}` | ID'ye göre log detayı |
| `GET` | `/api/logentries/search` | Filtreli log arama |
| `POST` | `/api/logentries` | Yeni log kaydı oluştur |
| `POST` | `/api/logentries/bulk-import` | Dosyadan toplu log import |
| `DELETE` | `/api/logentries/{id}` | Log kaydını sil |

### Log Analizi (`/api/loganalysis`)

| Method | Endpoint | Açıklama |
|--------|----------|----------|
| `POST` | `/api/loganalysis/run` | Analiz çalıştır |
| `GET` | `/api/loganalysis/results/{id}` | Analiz sonucunu getir |
| `GET` | `/api/loganalysis/statistics` | İstatistikleri getir |
| `GET` | `/api/loganalysis/errors/summary` | Hata özetini getir |

### Log Kaynakları (`/api/logsources`)

| Method | Endpoint | Açıklama |
|--------|----------|----------|
| `GET` | `/api/logsources` | Tüm aktif kaynakları listele |
| `POST` | `/api/logsources` | Yeni kaynak ekle |
| `PATCH` | `/api/logsources/{id}` | Kaynağı aktif/pasif yap |

### Alarmlar (`/api/alerts`)

| Method | Endpoint | Açıklama |
|--------|----------|----------|
| `GET` | `/api/alerts` | Aktif alarmları listele |
| `POST` | `/api/alerts` | Yeni alarm kuralı oluştur |

---

## 📦 Kullanılan Teknolojiler ve Paketler

| Katman | Teknoloji | Amaç |
|--------|-----------|------|
| Domain | MediatR | Domain Event desteği |
| Application | MediatR 12 | CQRS ve Mediator pattern |
| Application | FluentValidation 11 | Komut doğrulama |
| Application | AutoMapper 12 | Nesne dönüşümü |
| Infrastructure | EF Core 9 | ORM ve veritabanı erişimi |
| Infrastructure | SQL Server Provider | MSSQL bağlantısı |
| Infrastructure | StackExchange.Redis | Önbellekleme |
| Infrastructure | Hangfire | Arka plan iş yönetimi |
| API | Serilog | Yapılandırılmış loglama |
| API | Swashbuckle | Swagger dokümantasyonu |
| API | JWT Bearer | Kimlik doğrulama |
| API | SignalR | Gerçek zamanlı iletişim |
| Test | xUnit | Birim test çerçevesi |
| Test | FluentAssertions | Test doğrulama |
| Test | Moq | Mock nesneleri |

---

## 🧪 Testleri Çalıştırma

```bash
# Tüm testleri çalıştır
dotnet test

# Belirli bir katmanın testlerini çalıştır
dotnet test tests\LogAnalysis.Domain.Tests
dotnet test tests\LogAnalysis.Application.Tests
dotnet test tests\LogAnalysis.Infrastructure.Tests

# Detaylı çıktı ile çalıştır
dotnet test --verbosity normal
```

Test projeleri bağımsız çalışacak şekilde tasarlanmıştır. Domain ve Application testleri veritabanı gerektirmez; Infrastructure testleri ise parser'ları in-memory stream'ler üzerinden test eder.

---

## 📁 Proje Yapısı

```
LogAnalysis/
├── src/
│   ├── LogAnalysis.Domain/          # Entity, Enum, ValueObject, Event
│   ├── LogAnalysis.Application/     # CQRS, Handler, Validator, DTO
│   ├── LogAnalysis.Infrastructure/  # EF Core, Repository, Parser, Job
│   └── LogAnalysis.API/             # Controller, Middleware, Program.cs
├── tests/
│   ├── LogAnalysis.Domain.Tests/
│   ├── LogAnalysis.Application.Tests/
│   └── LogAnalysis.Infrastructure.Tests/
├── docker/
│   ├── Dockerfile
│   └── docker-compose.yml
└── LogAnalysis.sln
```

---

## ⚙️ Yapılandırma Seçenekleri

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "MSSQL bağlantı dizesi",
    "Redis": "Redis bağlantı adresi"
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information"
    }
  },
  "JwtSettings": {
    "Secret": "En az 32 karakter gizli anahtar",
    "ExpiryMinutes": 60,
    "Issuer": "LogAnalysisAPI",
    "Audience": "LogAnalysisClient"
  }
}
```

### Log Seviyeleri

| Seviye | Değer | Açıklama |
|--------|-------|----------|
| Trace | 0 | En ayrıntılı seviye |
| Debug | 1 | Geliştirici hata ayıklama |
| Info | 2 | Genel bilgi mesajları |
| Warning | 3 | Dikkat gerektiren durumlar |
| Error | 4 | Hata mesajları |
| Fatal | 5 | Kritik sistem hataları |

---

## 🔒 Güvenlik

- JWT Bearer token ile endpoint koruması
- CORS politikası yapılandırması
- Global exception middleware ile hata maskeleme
- Hassas bağlantı bilgileri için environment variable desteği

Production ortamında `appsettings.json` içindeki `JwtSettings:Secret` değerini mutlaka güçlü ve benzersiz bir değerle değiştirin. Bağlantı dizelerini ortam değişkenleri üzerinden geçirmek güvenlik açısından önerilir.

---

## 🤝 Katkıda Bulunma

1. Bu repository'yi fork edin
2. Feature branch oluşturun: `git checkout -b feature/yeni-ozellik`
3. Değişikliklerinizi commit edin: `git commit -m 'Yeni özellik eklendi'`
4. Branch'inizi push edin: `git push origin feature/yeni-ozellik`
5. Pull Request açın

---

## 📄 Lisans

Bu proje MIT lisansı altında lisanslanmıştır.
