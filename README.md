# Tekerya: car dealership and service management

> **Türkçe özet:** Tekerya, kurmaca bir oto galeri ve servis için geliştirilmiş bir ASP.NET Core MVC uygulamasıdır. Ziyaretçiler araçlara bakıp bilgi ister, üyeler servis randevusu alır. Yönetici araçları, müşterileri, satışları, servis kayıtlarını ve randevuları panelden yönetir.

A web application for a fictional car dealership with its own repair shop. Visitors browse cars and ask about them, members book service appointments, and staff run everything from an admin panel. The interface is in Turkish.

**Live demo:** [tekerya.somee.com](https://tekerya.somee.com)

The login pages show a shared member and admin account you can use. Data is fictional and resets every night. The demo runs on free hosting, so the first page can load slowly and the host adds a small ad at the bottom.

![Home page with a banner and featured cars](docs/images/anasayfa.png)

## Features

**Public site**

- Car listing with brand and price filters, search and detail pages
- Request form for each car: ask a question, arrange a viewing or say you want to buy
- Member registration and login
- Service appointments: members pick a day and hour, follow the status and estimated delivery date on their account page, and can cancel a pending request

**Admin panel**

- Dashboard with cars for sale, monthly sales, open service jobs and recent records
- Management of cars, brands, customers, sales, service records, sliders, users and roles
- Approve or reject appointment requests, then open a service record from an approved one with a single click
- Follow purchase requests and turn one into a sale with the car and customer filled in
- Search across cars, customers and license plates

| Admin dashboard | Appointments |
| --- | --- |
| ![Admin dashboard](docs/images/panel.png) | ![Appointment list](docs/images/randevular.png) |

## Business rules

- Selling a car takes it off sale in the same `SaveChanges` call. A sold car cannot be sold twice.
- Deleting a sale puts the car back on sale and reopens the request it came from.
- An hour can hold one appointment. Taken hours are disabled in the form, checked again on the server, and enforced by a unique filtered index, so two simultaneous requests cannot both succeed. Rejecting or cancelling a request frees that hour again.
- Appointments cannot be on Sundays, in the past or more than three months ahead.
- A decided appointment cannot be changed again.
- Admins cannot delete, deactivate or demote their own account, so the panel always has an admin.
- A brand with cars, a role with users and a customer with sales cannot be deleted.
- Deleting or deactivating a user, or changing their role, ends their open sessions.

## Tech stack

- .NET 8, ASP.NET Core MVC with Razor views
- Entity Framework Core 8 and SQL Server
- Cookie authentication with role-based policies, hashed passwords
- Bootstrap 5
- xUnit

## Architecture

| Project | Responsibility |
| --- | --- |
| `OtoServisSatis.Entities` | Entity classes |
| `OtoServisSatis.Data` | `DbContext`, repositories, migrations |
| `OtoServisSatis.Service` | Service layer between controllers and repositories |
| `OtoServisSatis.WebUI` | Controllers, views, admin area |
| `OtoServisSatis.Tests` | Tests for the sales, appointment and deletion rules |

## Run it locally

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and SQL Server LocalDB, which comes with Visual Studio.

```bash
git clone https://github.com/keskinyasin/Tekerya.git
cd Tekerya
dotnet tool install --global dotnet-ef --version 8.*
```

Choose the login for the first admin account. It is kept in User Secrets, not in the repository:

```bash
dotnet user-secrets set "AdminSeed:Email" "admin@example.com" --project OtoServisSatis.WebUI
dotnet user-secrets set "AdminSeed:Password" "choose-a-password" --project OtoServisSatis.WebUI
```

Create the database and start the app:

```bash
dotnet ef database update --project OtoServisSatis.Data --startup-project OtoServisSatis.WebUI
dotnet run --project OtoServisSatis.WebUI --launch-profile https
```

Open `https://localhost:7122`. The admin panel is at `/Admin/Login`. In development, an empty database is filled with fictional sample cars, customers and sales.

To use another SQL Server, set `ConnectionStrings:DefaultConnection` in User Secrets.

## Demo mode

Setting `Demo:Enabled` to `true` turns the app into a public demo:

- Migrations run on startup and the database is filled with fictional data
- Data resets every night at 04:00 Turkish time, and whenever the app restarts
- The login pages show a shared admin and member account
- File uploads and changes to users, roles and sliders are blocked

**All data is deleted on every start**, so use a separate database. Put the server settings in `appsettings.Production.json`, which Git ignores.

## Tests

```bash
dotnet test
```

The tests use in-memory fakes, so they do not need a database.

## Known limitations

- Members cannot move an appointment, only cancel it while it is pending
- No email notifications
- No online payment by design: used cars are paid for and transferred in person
- Lists have no paging

## Author

Yasin Keskin, [github.com/keskinyasin](https://github.com/keskinyasin)
