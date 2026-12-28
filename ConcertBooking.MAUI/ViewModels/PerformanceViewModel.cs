using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConcertBooking.MAUI.DTOs;
using ConcertBooking.MAUI.Models;
using ConcertBooking.MAUI.Services;
using ConcertBooking.MAUI.Views;

namespace ConcertBooking.MAUI.ViewModels;

public partial class PerformanceViewModel : ObservableObject
{
    private readonly ApiService _apiService;

    public PerformanceViewModel(ApiService apiService)
    {
        _apiService = apiService;
    }

    [ObservableProperty]
    private Concert? selectedConcert;

    [ObservableProperty]
    private ObservableCollection<Performance> performances = [];

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string? errorMessage;

    [RelayCommand]
    private async Task LoadPerformancesAsync()
    {
        if (IsBusy || SelectedConcert is null)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var performancesFromApi = await _apiService.GetPerformancesAsync(SelectedConcert.Id);

            Performances = new ObservableCollection<Performance>(performancesFromApi.Select(dto => new Performance
                {
                    Id = dto.Id,
                    DateTime = dto.DateTime,
                    Location = dto.Location,
                    ConcertId = dto.ConcertId,
                    NumberOfBookings = dto.NumberOfBookings
                }));
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Could not connect to the API.";
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "The request was cancelled or timed out.";
        }
        catch (Exception)
        {
            ErrorMessage = "An unexpected error occurred.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task BookPerformanceAsync(Performance? performance)
    {
        if (performance is null)
            return;

        await Shell.Current.GoToAsync(nameof(BookingPage), new Dictionary<string, object>{ ["SelectedPerformance"] = performance});
    }

    [RelayCommand]
    private async Task ShowBookingsAsync(Performance? performance)
    {
        if (performance is null || SelectedConcert is null)
            return;

        await Shell.Current.GoToAsync(nameof(PerformanceBookingsPage),
            new Dictionary<string, object>
            {
                ["SelectedPerformance"] = performance,
                ["SelectedConcert"] = SelectedConcert
            });
    }
}
