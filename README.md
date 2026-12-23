# Barbershop Booking System (BerberSaaS)

[Türkçe](README.tr.md)

A booking site and admin panel for a barbershop, written in C# with ASP.NET Core MVC. Customers pick a service, a barber and a free hour. The shop approves the booking and gives loyalty points when the job is done.

The interface is in Turkish.

![Booking page](docs/booking.png)

![Daily calendar in the admin panel](docs/calendar.png)

## What it does

- Customers sign up with a phone number, book an hour and see their past bookings.
- Hours that are already taken are greyed out. The database also has a unique index, so two people can't book the same barber at the same time.
- The admin panel has a booking list, a daily calendar, customers, staff, prices and monthly numbers.
- Each finished booking gives points. Enough points means a free haircut.
- Customers can rate the barber once per finished booking.
- Shop name, colors, opening hours and photos can be changed from the settings page.

## Running it

You need Windows, the .NET 8 SDK (or newer) and SQL Server LocalDB, which comes with Visual Studio.

```bash
git clone https://github.com/tayronuk/barbershop-booking-system.git
cd barbershop-booking-system/BerberSaaS
dotnet run --launch-profile http
```

Open http://localhost:5080. The first start creates a database called `BerberSaaSDemo` with a made-up shop in it.

The admin panel is at `/Admin`. Login is `admin` / `demo1234`. Change it from "Şifre Değiştir" if you use this for anything real.

To use another SQL Server, change the connection string in `appsettings.json`.

## Limits

- Despite the name, one install runs one shop.
- Every booking is one hour long.
- It doesn't send SMS or email. The calendar only has a WhatsApp link for reminders.
