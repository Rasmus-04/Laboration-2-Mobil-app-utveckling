using CommunityToolkit.Mvvm.ComponentModel;

namespace ConcertBooking.MAUI.Models;

public partial class Performance : ObservableObject
{
    public int Id { get; set; }

    public DateTime DateTime { get; set; }

    public string Location { get; set; } = string.Empty;

    public int ConcertId { get; set; }

    [ObservableProperty]
    private int numberOfBookings;
}