# 🌊 Marine Risk Monitoring System

Система за оценка на рискови морски зони в реално време, изградена с ASP.NET Core 8.

## 📋 Описание

Приложението визуализира морски зони по Черноморското крайбрежие на България и оценява нивото на риск въз основа на метеорологични условия — вятър, вълни, видимост и морски течения.

## 🚀 Функционалности

- **Интерактивна карта** — Leaflet.js с цветово кодиране на рисковите зони
- **Класификация на риск** — 4 нива: Нисък / Умерен / Висок / Критичен
- **Метео мониторинг** — интеграция с OpenWeatherMap API
- **Автоматично обновяване** — на всеки 30 секунди
- **Статистика** — обобщение и детайли по зони
- **История** — лог на рисковите оценки

## 🏗️ Архитектура
MaritimeRisk.sln
├── MaritimeRisk.Web           → ASP.NET Core MVC (UI + Controllers + API)
├── MaritimeRisk.Core          → Entities, Enums, RiskCalculator
├── MaritimeRisk.Infrastructure → EF Core, DbContext, Repositories
└── MaritimeRisk.BackgroundJobs → WeatherFetcherJob, WeatherSimulatorJob

## 🗄️ База данни

| Таблица | Описание |
|---|---|
| `Zones` | Морски зони (координати, радиус) |
| `WeatherSnapshots` | Текущи метео данни — 1 ред на зона (UPDATE) |
| `RiskProfiles` | Правила за класификация на риск |
| `RiskAssessmentLogs` | История на оценките (на 15 мин) |

## ⚙️ Технологии

- ASP.NET Core 8 MVC
- Entity Framework Core 8 + SQLite
- Leaflet.js
- Bootstrap 5
- OpenWeatherMap API
- Background Services (IHostedService)

## 🛠️ Инсталация

### Изисквания
- .NET 8 SDK
- Visual Studio 2022

### Стъпки

```bash
git clone https://github.com/PetarStalev1/marine-risk-monitoring-system.git
cd marine-risk-monitoring-system

dotnet restore
```

Добави API ключ в `MaritimeRisk.Web/appsettings.json`:
```json
"WeatherApi": {
  "ApiKey": "ТВОЯТ_OPENWEATHERMAP_КЛЮЧ"
}
```

```bash
dotnet ef database update --project MaritimeRisk.Infrastructure --startup-project MaritimeRisk.Web

dotnet run --project MaritimeRisk.Web
```

Отвори браузър на `https://localhost:7178`

## 🗺️ Морски зони

| Зона | Координати |
|---|---|
| Варненски залив | 43.18°N, 27.95°E |
| Бургаски залив | 42.48°N, 27.72°E |
| Каварненски нос | 43.43°N, 28.34°E |
| Калиакрия | 43.35°N, 28.47°E |
| Шабленска зона | 43.53°N, 28.58°E |
| Несебърски архипелаг | 42.66°N, 27.74°E |

## 📊 Класификация на риск

| Ниво | Цвят | Условия |
|---|---|---|
| Нисък | 🟢 | Вятър < 15 kn, Вълни < 1.5 m |
| Умерен | 🟡 | Вятър < 33 kn, Вълни < 3 m |
| Висок | 🟠 | Вятър < 64 kn, Вълни < 6 m |
| Критичен | 🔴 | Вятър ≥ 64 kn, Вълни ≥ 6 m |
