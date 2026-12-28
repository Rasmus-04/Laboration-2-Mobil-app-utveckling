using ConcertBooking.MAUI.Models;
using ConcertBooking.MAUI.ViewModels;

namespace ConcertBooking.MAUI.Views;

public partial class PerformanceBookingsPage : ContentPage, IQueryAttributable
{
    private readonly PerformanceBookingsViewModel _viewModel;

    public PerformanceBookingsPage(PerformanceBookingsViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("SelectedPerformance", out var performance) && performance is Performance selectedPerformance)
        {
            _viewModel.SelectedPerformance = selectedPerformance;
        }

        if (query.TryGetValue("SelectedConcert", out var concert) && concert is Concert selectedConcert)
        {
            _viewModel.SelectedConcert = selectedConcert;
        }

        _ = _viewModel.LoadBookingsCommand.ExecuteAsync(null);
    }
}