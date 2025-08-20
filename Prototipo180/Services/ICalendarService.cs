using Google.Apis.Calendar.v3.Data;
using System.Security.Claims;

namespace Prototipo180.Services;

public interface ICalendarService
{
    Task<IList<Event>> GetUpcomingEventsAsync(ClaimsPrincipal user, int trainerId);
    Task<string> CreateAppointmentAsync(ClaimsPrincipal user, int trainerId, DateTime dateTime, string phone, string specialty);
}
