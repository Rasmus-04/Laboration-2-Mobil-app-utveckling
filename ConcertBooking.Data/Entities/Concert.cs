using System.ComponentModel.DataAnnotations;

namespace ConcertBooking.Data.Entities;

public class Concert
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public ICollection<Performance> Performances { get; set; } = new List<Performance>();
}