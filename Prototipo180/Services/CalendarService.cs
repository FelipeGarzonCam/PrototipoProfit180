using Google.Apis.Auth.AspNetCore3;
using Google.Apis.Calendar.v3;
using GoogleCalendarApi = Google.Apis.Calendar.v3.CalendarService;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;
using System.Security.Claims;

namespace Prototipo180.Services;

public class CalendarService : ICalendarService
{
    private readonly IGoogleAuthProvider _auth;
    private readonly IConfiguration _cfg;

    public CalendarService(IGoogleAuthProvider auth, IConfiguration cfg)
    {
        _auth = auth;
        _cfg = cfg;
    }

    private string GetCalendarId(int trainerId)
        => _cfg[$"GoogleCalendar:Calendars:{trainerId}"];

    private async Task<GoogleCalendarApi> GetClientAsync(ClaimsPrincipal user)
    {
        // ✅ CORRECTO - Pasa null como primer parámetro y CancellationToken como segundo
        var cred = await _auth.GetCredentialAsync(null, CancellationToken.None)
                   ?? throw new InvalidOperationException("Credencial de Google no encontrada.");

        return new GoogleCalendarApi(
            new BaseClientService.Initializer
            {
                HttpClientInitializer = cred,
                ApplicationName = "Prototipo 180"
            });
    }


    public async Task<IList<Event>> GetUpcomingEventsAsync(ClaimsPrincipal user, int trainerId)
    {
        var svc = await GetClientAsync(user);
        var req = svc.Events.List(GetCalendarId(trainerId));
        req.TimeMin = DateTime.UtcNow;
        req.MaxResults = 50;
        req.SingleEvents = true;
        req.OrderBy = EventsResource.ListRequest.OrderByEnum.StartTime;

        return (await req.ExecuteAsync()).Items ?? [];
    }

    public async Task<string> CreateAppointmentAsync(
        ClaimsPrincipal user, int trainerId,
        DateTime dateTime, string phone, string specialty)
    {
        var svc = await GetClientAsync(user);
        var newEvt = new Event
        {
            Summary = $"{specialty} – Cliente",
            Description = $"Teléfono: {phone}",
            Start = new EventDateTime { DateTime = dateTime },
            End = new EventDateTime { DateTime = dateTime.AddMinutes(60) }
        };

        var inserted = await svc.Events.Insert(newEvt, GetCalendarId(trainerId)).ExecuteAsync();
        return inserted.Id;
    }
}
