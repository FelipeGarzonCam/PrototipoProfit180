using System.ComponentModel.DataAnnotations;

namespace Prototipo180.Models
{
    public class Payment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El ID de usuario es obligatorio")]
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "El ID de reserva es obligatorio")]
        public int BookingId { get; set; }

        [Required(ErrorMessage = "El monto es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a cero")]
        public decimal Amount { get; set; }

        [StringLength(50, ErrorMessage = "El estado no puede exceder 50 caracteres")]
        public string Status { get; set; } = "Pending";

        [StringLength(100, ErrorMessage = "El método de pago no puede exceder 100 caracteres")]
        public string PaymentMethod { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "El ID de transacción Wompi no puede exceder 100 caracteres")]
        public string? WompiTransactionId { get; set; }  // Propiedad agregada para integrar con Wompi

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relaciones (para EF Core)
        public virtual ApplicationUser User { get; set; } = null!;
        public virtual Booking Booking { get; set; } = null!;
    }
}
