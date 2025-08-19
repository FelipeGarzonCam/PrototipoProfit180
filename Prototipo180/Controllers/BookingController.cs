using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prototipo180.Data;
using Prototipo180.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Prototipo180.Controllers
{
    [Authorize]  // Opcional: Requiere login
    public class BookingController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;

        public BookingController(IConfiguration configuration, ApplicationDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        // Otras acciones del controlador aquí...

        [HttpPost]
        public async Task<IActionResult> CreatePaymentForBooking(int bookingId, decimal amount)
        {
            // Validaciones
            if (bookingId <= 0 || amount <= 0)
            {
                return BadRequest(new { success = false, message = "Parámetros inválidos" });
            }

            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking == null)
            {
                return NotFound(new { success = false, message = "Reserva no encontrada" });
            }

            var userEmail = User.Identity?.Name;
            var userId = User.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userEmail) || string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { success = false, message = "Usuario no autenticado" });
            }

            // Datos para Wompi
            var wompiData = new
            {
                amount_in_cents = (int)(amount * 100),
                currency = "COP",
                customer_email = userEmail,
                payment_method = new { type = "CARD", installments = 1 },
                reference = $"booking-{bookingId}-{DateTime.UtcNow.Ticks}",
                customer_data = new { phone_number = "+573001234567", full_name = userEmail }
            };

            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _configuration["Wompi:TestPrivateKey"]);

            var json = JsonSerializer.Serialize(wompiData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync($"{_configuration["Wompi:TestApiUrl"]}/transactions", content);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                var transaction = JsonSerializer.Deserialize<JsonElement>(result);

                string wompiTransactionId;
                try
                {
                    wompiTransactionId = transaction.GetProperty("data").GetProperty("id").GetString() ?? string.Empty;
                }
                catch
                {
                    return Json(new { success = false, message = "Error al parsear respuesta de Wompi" });
                }

                // Línea ~99: Crear el pago con WompiTransactionId
                var payment = new Payment
                {
                    UserId = userId,
                    BookingId = bookingId,
                    Amount = amount,
                    WompiTransactionId = wompiTransactionId,  // Asignación corregida
                    Status = "Pending",
                    PaymentMethod = "CARD",
                    CreatedAt = DateTime.UtcNow
                };

                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();

                // Línea ~108: Acceso a WompiTransactionId
                var transactionId = payment.WompiTransactionId;  // Uso corregido (puedes usarlo en logs o respuestas)

                return Json(new { success = true, transactionId = transactionId });
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return Json(new { success = false, message = $"Error al procesar el pago: {errorContent}" });
        }

        // Otras acciones del controlador aquí...
    }
}
