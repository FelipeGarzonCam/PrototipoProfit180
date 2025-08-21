using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;

public class CalendarServiceProxy
{
    private readonly CalendarService _svc;

    public CalendarServiceProxy(IConfiguration cfg)
    {
        var keyPath = cfg["Google:CalendarKeyPath"];   // "Credentials/profit180-sa.json"

        var credential = GoogleCredential
            .FromFile(keyPath)
            .CreateScoped(CalendarService.Scope.Calendar);

        _svc = new CalendarService(new BaseClientService.Initializer
        {
            HttpClientInitializer = credential,
            ApplicationName = "Profit 180"
        });
    }

    // Ejemplo de inserción de evento
    public async Task<string> CrearEventoAsync(string calendarId, Event ev)
    {
        var req = _svc.Events.Insert(ev, calendarId);
        var creado = await req.ExecuteAsync();
        return creado.Id;
    }
}
