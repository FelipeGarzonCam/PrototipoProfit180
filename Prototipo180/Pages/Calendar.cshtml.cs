using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Prototipo180.Services;
using System.ComponentModel.DataAnnotations;

namespace Prototipo180.Pages;

[Authorize]
public class CalendarModel : PageModel
{
    private readonly ICalendarService _calendar;
    private readonly ILogger<CalendarModel> _log;

    public CalendarModel(ICalendarService calendar, ILogger<CalendarModel> log)
    {
        _calendar = calendar;
        _log = log;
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

    // POST /Calendar
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            StatusMessage = "Completa los campos requeridos.";
            return Page();
        }

        try
        {
            var id = await _calendar.CreateAppointmentAsync(
                     User, SelectedTrainer, AppointmentDateTime, Phone, Specialty);

            StatusMessage = $"¡Cita confirmada! ID: {id}";
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "❌ Error al crear cita");
            StatusMessage = $"Error: {ex.Message}";
        }

        return Page();
    }
}
