namespace ConcertBooking.MAUI.Models;

public class Booking
{
    public int Id { get; set; }

    public int PerformanceId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string CustomerEmail { get; set; } = string.Empty;
}