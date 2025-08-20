using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;           // modelos y enums
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace Prototipo180.Services;

// ── IMPORTANTE ──
//   1) NO vuelvas a llamar a tu clase distinta de este archivo “CalendarService”
//   2) Inyéctala como Singleton en Program.cs
public sealed class CalendarService : ICalendarService
{
    private readonly ILogger<CalendarService> _log;
    private readonly Google.Apis.Calendar.v3.CalendarService _g;   // cliente oficial
    private readonly IConfiguration _cfg;

    public CalendarService(IConfiguration cfg, ILogger<CalendarService> log)
    {
        _cfg = cfg;
        _log = log;

        var keyPath = _cfg["GoogleCalendar:ServiceAccountKeyPath"];

        var cred = GoogleCredential.FromFile(keyPath)
                                   .CreateScoped(
                                     Google.Apis.Calendar.v3.CalendarService.Scope.Calendar);

        _g = new Google.Apis.Calendar.v3.CalendarService(
             new BaseClientService.Initializer
             {
                 HttpClientInitializer = cred,
                 ApplicationName = "Profit 180"
             });
    }

    public async Task<IList<Event>> GetUpcomingEventsAsync(
        ClaimsPrincipal _, int trainerId)
    {
        var cal = _cfg[$"GoogleCalendar:Calendars:{trainerId}"] ?? "primary";

        var req = _g.Events.List(cal);
        req.SingleEvents = true;
        req.ShowDeleted = false;
        req.TimeMin = DateTime.UtcNow;
        req.TimeMax = DateTime.UtcNow.AddDays(30);
        req.MaxResults = 100;
        req.OrderBy = EventsResource.ListRequest.OrderByEnum.StartTime;

        return (await req.ExecuteAsync()).Items ?? new List<Event>();
    }

    public async Task<string> CreateAppointmentAsync(
        ClaimsPrincipal user,
        int trainerId,
        DateTime at,
        string phone,
        string specialty)
    {
        var cal = _cfg[$"GoogleCalendar:Calendars:{trainerId}"] ?? "primary";

        var ev = new Event
        {
            Summary = $"Cita: {specialty}",
            Description = $"Cliente: {user.Identity?.Name ?? "Invitado"}\nTeléfono: {phone}",
            Start = new EventDateTime { DateTime = at, TimeZone = "America/Bogota" },
            End = new EventDateTime { DateTime = at.AddMinutes(60), TimeZone = "America/Bogota" }
        };

        return (await _g.Events.Insert(ev, cal).ExecuteAsync()).Id!;
    }
}
