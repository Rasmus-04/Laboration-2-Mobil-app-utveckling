namespace ConcertBooking.MAUI.DTOs;

public class CreateBookingDto
{
    public int PerformanceId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
}