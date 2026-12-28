namespace ConcertBooking.API.DTOs;

public class ConcertDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int NumberOfBookings { get; set; }
}