namespace Prototipo180.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string ServiceType { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }
        public string Status { get; set; } = "Pending";
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public virtual ApplicationUser User { get; set; } = null!;
    }
}
