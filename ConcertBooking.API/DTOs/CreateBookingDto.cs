using System.ComponentModel.DataAnnotations;

namespace ConcertBooking.API.DTOs;

public class CreateBookingDto
{
    [Required]
    public int PerformanceId { get; set; }

    [Required]
    [MaxLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(254)]
    public string CustomerEmail { get; set; } = string.Empty;
}