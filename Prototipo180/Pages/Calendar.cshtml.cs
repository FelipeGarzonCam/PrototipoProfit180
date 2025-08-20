using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Prototipo180.Services;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;

namespace Prototipo180.Pages;

[Authorize] // Asegura que solo usuarios autenticados puedan ver esta página
public class CalendarModel : PageModel
{
    private readonly ICalendarService _calendarService;

    public CalendarModel(ICalendarService calendarService)
    {
        _calendarService = calendarService;
    }

    // --- Propiedades para la Vista (vinculadas al formulario) ---

    [BindProperty]
    public int SelectedTrainer { get; set; } = 1; // Preselecciona el primer entrenador

    [BindProperty, Required(ErrorMessage = "La fecha y hora son requeridas.")]
    [Display(Name = "Fecha y Hora")]
    public DateTime AppointmentDateTime { get; set; }

    [BindProperty, Required(ErrorMessage = "El teléfono es requerido.")]
    [Phone(ErrorMessage = "El formato del teléfono no es válido.")]
    [Display(Name = "Teléfono de Contacto")]
    public string Phone { get; set; } = string.Empty;

    [BindProperty, Required]
    [Display(Name = "Especialidad")]
    public string Specialty { get; set; } = "PersonalTraining";

    public string? StatusMessage { get; set; }

    // --- Datos para la UI (no del formulario) ---

    public List<TrainerDto> Trainers { get; } = new()
    {
        new(1, "Andrea López", "Fuerza & HIIT"),
        new(2, "Carlos Mejía", "Nutrición"),
        new(3, "Sofía Ramírez", "Psicología Deportiva")
    };

    // --- Handlers ---

    public void OnGet()
    {
        // Se ejecuta cuando la página carga por primera vez
        // Podemos pre-llenar la fecha si queremos
        AppointmentDateTime = DateTime.Now.AddDays(1);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            // Si el formulario no es válido, se vuelve a mostrar con los errores
            return Page();
        }

        try
        {
            // Llama al servicio para crear el evento en Google Calendar
            var eventId = await _calendarService.CreateAppointmentAsync(
                User,
                SelectedTrainer,
                AppointmentDateTime,
                Phone,
                Specialty);

            StatusMessage = $"¡Cita creada con éxito! El ID de tu reserva es: {eventId}";
        }
        catch (Exception ex)
        {
            // Manejo de errores en caso de que la API de Google falle
            StatusMessage = $"Error al crear la cita: {ex.Message}. Inténtalo de nuevo.";
        }

        return Page();
    }

    // --- DTO Auxiliar (solo para la UI) ---
    public record TrainerDto(int Id, string Name, string Specialty);
}
