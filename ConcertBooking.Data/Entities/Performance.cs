using System.ComponentModel.DataAnnotations;

namespace ConcertBooking.Data.Entities;

public class Performance
{
    public int Id { get; set; }

    public DateTime DateTime { get; set; }

    [Required]
    [MaxLength(150)]
    public string Location { get; set; } = string.Empty;

    public int ConcertId { get; set; }

    public Concert Concert { get; set; } = null!;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}