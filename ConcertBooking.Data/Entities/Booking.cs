using System.ComponentModel.DataAnnotations;

namespace ConcertBooking.Data.Entities;

public class Booking
{
    public int Id { get; set; }

    public int PerformanceId { get; set; }

    public Performance Performance { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(254)]
    public string CustomerEmail { get; set; } = string.Empty;
}