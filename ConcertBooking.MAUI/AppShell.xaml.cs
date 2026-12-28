using ConcertBooking.MAUI.Views;

namespace Laboration_2_Rasmus_Serrestam;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(PerformancePage), typeof(PerformancePage));
        Routing.RegisterRoute(nameof(BookingPage), typeof(BookingPage));
        Routing.RegisterRoute(nameof(PerformanceBookingsPage), typeof(PerformanceBookingsPage));
    }
}