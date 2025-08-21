using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Prototipo180.Services;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json;

namespace Prototipo180.Pages;

[Authorize]
public class CalendarModel : PageModel
{
    private readonly ICalendarService _calendar;
    private readonly ILogger<CalendarModel> _log;
    private readonly IConfiguration _config;
    private readonly IHttpClientFactory _httpClientFactory;

    public CalendarModel(ICalendarService calendar, ILogger<CalendarModel> log,
                        IConfiguration config, IHttpClientFactory httpClientFactory)
    {
        _calendar = calendar;
        _log = log;
        _config = config;
        _httpClientFactory = httpClientFactory;
    }

    [BindProperty] public int SelectedTrainer { get; set; }
    [BindProperty] public string Specialty { get; set; } = string.Empty;
    [BindProperty, Required] public DateTime AppointmentDateTime { get; set; }
    [BindProperty, Required] public string Phone { get; set; } = string.Empty;

    public string? StatusMessage { get; set; }

    // GET /Calendar
    public void OnGet() => _log.LogInformation("Página Calendar cargada");

    // GET /Calendar?handler=CheckAuth
    public JsonResult OnGetCheckAuth() =>
        new(new { isAuthenticated = User.Identity?.IsAuthenticated ?? false });

    // GET /Calendar?handler=Events&trainerId=1
    public async Task<IActionResult> OnGetEventsAsync(int trainerId)
    {
        try
        {
            var items = await _calendar.GetUpcomingEventsAsync(User, trainerId);

            var json = items.Select(e => new
            {
                title = e.Summary ?? "Sin título",
                start = e.Start?.DateTime?.ToString("yyyy-MM-ddTHH:mm:ss") ?? e.Start?.Date,
                end = e.End?.DateTime?.ToString("yyyy-MM-ddTHH:mm:ss") ?? e.End?.Date,
                isBusy = !(e.Summary?.Contains("Disponible", StringComparison.OrdinalIgnoreCase) ?? false)
            });

            return new JsonResult(json);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "❌ Error al obtener eventos");
            return BadRequest(new { error = ex.Message });
        }
    }

    // POST /Calendar - CORREGIDO: Fecha y WhatsApp mejorado
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            StatusMessage = "Completa los campos requeridos.";
            return Page();
        }

        try
        {
            // CORREGIDO: Manejar la fecha correctamente sin conversión de zona horaria
            // El cliente ya envía la hora local correcta
            var appointmentTime = DateTime.SpecifyKind(AppointmentDateTime, DateTimeKind.Local);

            var id = await _calendar.CreateAppointmentAsync(
                     User, SelectedTrainer, appointmentTime, Phone, Specialty);

            StatusMessage = $"¡Cita confirmada! ID: {id}";

            // AGREGADO: Para mostrar modal con datos para WhatsApp
            TempData["ShowModal"] = "true";
            TempData["AppointmentData"] = JsonSerializer.Serialize(new
            {
                TrainerName = GetTrainerName(SelectedTrainer),
                ServiceName = Specialty,
                AppointmentDate = appointmentTime.ToString("dddd, dd 'de' MMMM 'de' yyyy 'a las' HH:mm", new System.Globalization.CultureInfo("es-ES")),
                TrainerPhone = GetTrainerPhone(SelectedTrainer)
            });
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "❌ Error al crear cita");
            StatusMessage = $"Error: {ex.Message}";
        }

        return Page();
    }

    // AGREGADO: Métodos helper para obtener información del entrenador
    private string GetTrainerName(int trainerId)
    {
        var trainerNames = new Dictionary<int, string>
        {
            { 1, "Sebastián Castaño Merchan" },
            { 2, "Manuel Ricardo Martinez" },
            { 3, "Diego Andres Muriel" },
            { 4, "Juan Pablo Cardenas" }
        };
        return trainerNames.GetValueOrDefault(trainerId, "Entrenador");
    }

    private string GetTrainerPhone(int trainerId)
    {
        var trainerPhones = new Dictionary<int, string>
        {
            { 1, "3232118915" },
            { 2, "3001234568" },
            { 3, "3001234569" },
            { 4, "3001234570" }
        };
        return trainerPhones.GetValueOrDefault(trainerId, "3000000000");
    }
}
