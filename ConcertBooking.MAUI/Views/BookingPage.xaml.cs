using ConcertBooking.MAUI.Models;
using ConcertBooking.MAUI.ViewModels;

namespace ConcertBooking.MAUI.Views;

public partial class BookingPage : ContentPage, IQueryAttributable
{
    private readonly BookingViewModel _viewModel;

    public BookingPage(BookingViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("SelectedPerformance", out var value) && value is Performance performance)
        {
            _viewModel.SelectedPerformance = performance;
        }
    }
}