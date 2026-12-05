# 🚗 Автопарк – Система за управление на фирмен автопарк

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-10-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)
![Status](https://img.shields.io/badge/статус-в%20разработка-orange)

Уеб система, в която **служителите резервират и отчитат пътувания**, **мениджърът управлява автомобилите, горивото, обслужването и сроковете**, а **администраторът поддържа потребителите и правата**.

Системата работи **без GPS хардуер**. Пътуванията се отчитат чрез електронни пътни листове, а системата проверява данните: километражът не може да намалява, а при разход над нормата се подава сигнал.

> Дипломен проект за придобиване на трета степен на професионална квалификация
> Професия „Приложен програмист“, специалност „Приложно програмиране“
> **Ученик:** Филип Велков, 12А клас
> **Ръководител-консултант:** Павел Георгиев

---

## 🔑 Демо акаунти

| Роля | Имейл | Парола |
|---|---|---|
| Служител | employee@autopark.bg | Autopark2026 |
| Мениджър на автопарка | manager@autopark.bg | Autopark2026 |
| Администратор | admin@autopark.bg | Autopark2026 |

Акаунтите се създават автоматично при първото стартиране на приложението.

---

## ✨ Функционалности

### Реализирано
- Вход и изход с ASP.NET Core Identity; 3 роли; заключване след 5 грешни опита
- Меню и табло, различни за всяка роля
- Многослойна архитектура: Web → Services → Data → SQL Server
- База данни с 14 таблици, създадена с EF Core миграции; автоматично прилагане на миграциите и начални данни при стартиране
- Интерфейс на български с Bootstrap 5

### Предстои
- Автомобили, отдели и потребители (добавяне, редакция, изтриване, списъци)
- Резервации без застъпване, одобрение от мениджъра, пътни листове с ненамаляващ километраж
- Гориво и сигнал при разход над нормата с повече от 20%; обслужване по време и пробег
- Известия в приложението и по имейл 30 и 7 дни преди срок
- Отчети с графики, експорт в Excel, журнал на действията, календар
- Unit и интеграционни тестове, CI/CD с GitHub Actions, публикуване онлайн

---

## 🛠 Технологии

| Област | Технология |
|---|---|
| Сървърна част | C#, **ASP.NET Core MVC (.NET 10 LTS)**, Razor Views |
| Достъп до данни | **Entity Framework Core 10** (Code First, миграции) |
| База данни | **Microsoft SQL Server** (LocalDB за разработка) |
| Автентикация | **ASP.NET Core Identity** с роли |
| Фонови задачи | BackgroundService |
| Клиентска част | HTML5, CSS3, JavaScript, **Bootstrap 5**, FullCalendar, Chart.js |
| Excel експорт | ClosedXML |
| Имейли | MailKit (SMTP) |
| Тестове | xUnit, Moq, coverlet + ReportGenerator |
| CI/CD | GitHub Actions |

---

## 🏗 Архитектура

```
┌─────────────────────────────┐
│  Autopark.Web               │  Потребителски интерфейс
│  Controllers, Views,        │  (ASP.NET Core MVC, Identity)
│  ViewModels                 │
└──────────────┬──────────────┘
               │
┌──────────────▼──────────────┐
│  Autopark.Services          │  Бизнес логика
│  услуги, регистрирани в DI  │  (правила и проверки)
└──────────────┬──────────────┘
               │
┌──────────────▼──────────────┐
│  Autopark.Data              │  Достъп до данни
│  Entities, DbContext,       │  (EF Core)
│  Migrations, Seeding        │
└──────────────┬──────────────┘
               │
         ┌─────▼─────┐
         │ SQL Server│
         └───────────┘
```

Зависимостите вървят **само в една посока** (Web → Services → Data). Бизнес логиката е в отделен слой, за да може да се тества независимо от интерфейса и базата.

---

## 🚀 Стартиране локално

### Изисквания
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB (идва с Visual Studio) или друг SQL Server
- Visual Studio 2026 или VS Code

### Стъпки

```bash
git clone https://github.com/FilipVelkov08/autopark_project.git
cd autopark_project
dotnet run --project src/Autopark.Web
```

При първото стартиране приложението само създава базата `AutoparkDb`, ролите и демо акаунтите. Connection string-ът е в `src/Autopark.Web/appsettings.json` и по подразбиране сочи към `(localdb)\MSSQLLocalDB`.

---

## 📁 Структура на проекта

```
autopark_project/
├── src/
│   ├── Autopark.Web/          # Controllers, Views, ViewModels, wwwroot
│   ├── Autopark.Services/     # Бизнес логика (услуги)
│   └── Autopark.Data/         # Entities, Enums, DbContext, Migrations, Seeding
├── tests/
│   └── Autopark.Tests/        # Unit и интеграционни тестове
└── Autopark.slnx
```

---

## 📅 Етапи на разработка

| Етап | Срок | Статус |
|---|---|---|
| Концепция, проучване, структура, начална база данни | 16.11.2026 | ✅ Завършен |
| Работеща основа: вход, роли, автомобили, резервации, пътни листове | 18.12.2026 | 🟡 В процес |
| Гориво, обслужване, известия, отчети | 12.02.2027 | ⏳ Предстои |
| Тестове, CI/CD, публикуване | 26.03.2027 | ⏳ Предстои |
| Финално предаване | 19.04.2027 | ⏳ Предстои |

---

## 👨‍💻 Автор

**Филип Велков**, 12А клас
GitHub: [@FilipVelkov08](https://github.com/FilipVelkov08)

## 📄 Лиценз

Проектът е с лиценз [MIT](LICENSE).
