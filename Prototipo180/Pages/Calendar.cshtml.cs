using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Prototipo180.Services;
using System.ComponentModel.DataAnnotations;

namespace Prototipo180.Pages;

[Authorize] // Requiere autenticación
public class CalendarModel : PageModel
{
    private readonly ICalendarService _calendarService;

    public CalendarModel(ICalendarService calendarService)
    {
        _calendarService = calendarService;
    }

    [BindProperty] public int SelectedTrainer { get; set; }
    [BindProperty] public string Specialty { get; set; } = string.Empty;
    [BindProperty, Required] public DateTime AppointmentDateTime { get; set; }
    [BindProperty, Required] public string Phone { get; set; } = string.Empty;

    public string? StatusMessage { get; set; }

    public void OnGet()
    {
        // Página se carga vacía, la selección se hace por JavaScript
    }

    public async Task<IActionResult> OnGetEventsAsync(int trainerId)
    {
        try
        {
            var events = await _calendarService.GetUpcomingEventsAsync(User, trainerId);
            var eventItems = events.Select(e => new
            {
                title = e.Summary,
                start = e.Start.DateTime ?? DateTime.Parse(e.Start.Date),
                end = e.End.DateTime ?? DateTime.Parse(e.End.Date)
            });
            return new JsonResult(eventItems);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var eventId = await _calendarService.CreateAppointmentAsync(
                User, SelectedTrainer, AppointmentDateTime, Phone, Specialty);

            StatusMessage = $"¡Cita confirmada! ID de reserva: {eventId}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }

        return Page();
    }
}
