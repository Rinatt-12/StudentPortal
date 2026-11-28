# StudentPortal: ASP.NET Core Identity (5-апта үй тапсырмасы)

Тіркелу, кіру/шығу және рөлдік рұқсаттар (Admin / Student).

## Нұсқалар
- .NET 8 SDK (ASP.NET Core MVC)
- SQLite (EF Core 8.0.11)
- Microsoft.AspNetCore.Identity.EntityFrameworkCore 8.0.11

## Іске қосу қадамдары
```bash
git clone <GitHub-сілтемесі>
cd StudentPortal
dotnet tool install --global dotnet-ef        # бір рет

# Admin деректері репозиторийге жарияланбайды, user-secrets арқылы беріледі
dotnet user-secrets set "Admin:Email" "admin@example.com"
dotnet user-secrets set "Admin:Password" "<өз құпиясөзің, мин. 8 таңба, бас әріп + сан>"

dotnet ef migrations add InitialIdentity      # егер Migrations қалтасы әлі жоқ болса
dotnet ef database update
dotnet run
```
Қолданба іске қосылғанда `Admin` және `Student` рөлдері автоматты түрде бір рет құрылады.

## Рөлдер мен рұқсаттар
| Әрекет | Қонақ | Student | Admin |
|---|---|---|---|
| Студенттер тізімі | жоқ (Login-ге бағыттайды) | иә | иә |
| Студентті жою | жоқ | жоқ (AccessDenied) | иә |

## Қауіпсіздік
- Құпиясөз хэштеледі (Identity), ашық сақталмайды
- Admin email/құпиясөзі user-secrets арқылы беріледі, кодта жоқ
- Барлық POST әрекеттерінде `[ValidateAntiForgeryToken]`; Logout тек POST
- Рөл формадан қабылданбайды: сервер өзі `Student` береді
- `Delete` әрекеті серверде `[Authorize(Roles = "Admin")]` арқылы қорғалған

## Скриншоттар (`/screenshots`)
1. register.png  2. login.png  3. student-forbidden.png  4. admin-delete.png

## Қорытынды
(Өз тәжірибеңмен толтыр: кездескен бір мәселе және шешімі. ANSWERS.md ішінде үлгі бар.)
