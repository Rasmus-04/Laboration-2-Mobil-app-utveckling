using ConcertBooking.MAUI.Models;
using ConcertBooking.MAUI.ViewModels;

namespace ConcertBooking.MAUI.Views;

public partial class PerformancePage : ContentPage, IQueryAttributable
{
    private readonly PerformanceViewModel _viewModel;

    public PerformancePage(PerformanceViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("SelectedConcert", out var value) && value is Concert concert)
        {
            _viewModel.SelectedConcert = concert;

            _ = _viewModel.LoadPerformancesCommand.ExecuteAsync(null);
        }
    }
}