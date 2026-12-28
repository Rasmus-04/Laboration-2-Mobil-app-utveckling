using ConcertBooking.MAUI.Models;
using ConcertBooking.MAUI.ViewModels;

namespace ConcertBooking.MAUI.Views;

public partial class ConcertPage : ContentPage
{
    private readonly ConcertViewModel _viewModel;

    public ConcertPage(ConcertViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (_viewModel.Concerts.Count == 0)
        {
            _ = _viewModel.LoadConcertsCommand.ExecuteAsync(null);
        }
    }
}