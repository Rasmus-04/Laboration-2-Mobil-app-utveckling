namespace ConcertBooking.API.DTOs;

public class BookingDto
{
    public int Id { get; set; }

    public int PerformanceId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string CustomerEmail { get; set; } = string.Empty;
}