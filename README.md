# Profit 180 · Prototipo

Prototipo web para **Profit 180**, un servicio de entrenamiento personal, nutrición y psicología deportiva. Desde la página los clientes conocen los servicios y al equipo de entrenadores, crean una cuenta y **agendan citas** que quedan registradas en el Google Calendar de cada entrenador.

## ✨ Funcionalidades

- **Página principal**: presenta los servicios (entrenamiento personalizado en gimnasio, casa o parque, plan nutricional y psicología deportiva), el equipo con su perfil y las redes sociales.
- **Cuentas de usuario**: registro, inicio y cierre de sesión, y perfil, con ASP.NET Core Identity.
- **Agenda de citas**: el cliente elige entrenador, servicio, fecha y hora. La app consulta la disponibilidad y crea el evento en el **Google Calendar** del entrenador mediante una cuenta de servicio.
- **Confirmación por WhatsApp**: al agendar, la app arma un mensaje con los datos de la cita para enviarlo al entrenador.
- **Pagos (en pruebas)**: integración con la pasarela **Wompi** en modo *sandbox* para cobrar las reservas.

## 🛠️ Tecnologías

| | |
|---|---|
| Backend | ASP.NET Core 8 (Razor Pages y controladores MVC) |
| Datos | Entity Framework Core 8 + SQL Server (LocalDB) |
| Autenticación | ASP.NET Core Identity con cookies |
| Integraciones | Google Calendar API v3, WhatsApp, Wompi (sandbox) |
| Frontend | Bootstrap, CSS y JavaScript propios |

## 📁 Estructura

```
Prototipo180/
├── Pages/          Páginas Razor: Index, Services, Calendar, Payment, Account (Login, Register, Profile)
├── Controllers/    AccountController, BookingController (pagos con Wompi)
├── Services/       CalendarService: lectura y creación de eventos en Google Calendar
├── Models/         ApplicationUser, Booking, Payment
├── Data/           ApplicationDbContext
├── Migrations/     Migraciones de EF Core
└── wwwroot/        Estilos, scripts e imágenes
```

## ▶️ Cómo ejecutarlo

Requisitos: .NET 8 SDK y SQL Server LocalDB (viene con Visual Studio).

1. Clona el repositorio y abre `Prototipo180/Prototipo180.sln`.
2. Completa `Prototipo180/appsettings.json`:
   - `GoogleCalendar:Calendars`: el ID del calendario de cada entrenador (1 a 4).
   - `WhatsApp`: `AccessToken` y `PhoneNumberId` de tu app en Meta for Developers.
   - `Wompi`: tus llaves de prueba `TestPublicKey` y `TestPrivateKey`.
3. Crea una cuenta de servicio en Google Cloud con acceso a la API de Calendar, descarga su llave JSON y guárdala como `Prototipo180/Credentials/profit180-sa.json`. La carpeta está en `.gitignore`. Después comparte cada calendario con el correo de la cuenta de servicio.
4. Crea la base de datos y ejecuta la app:
   ```bash
   cd Prototipo180
   dotnet ef database update
   dotnet run
   ```

## 📌 Estado

Es un prototipo funcional (agosto de 2025). La agenda con Google Calendar está completa. Los pagos con Wompi funcionan solo en el entorno de pruebas.

---

Desarrollado por **Luis Felipe Garzón Camacho** · [GitHub](https://github.com/FelipeGarzonCam)
