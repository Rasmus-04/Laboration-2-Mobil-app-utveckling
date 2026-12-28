using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConcertBooking.MAUI.Models;
using ConcertBooking.MAUI.Services;
using ConcertBooking.MAUI.Views;

namespace ConcertBooking.MAUI.ViewModels;

public partial class ConcertViewModel : ObservableObject
{
    private readonly ApiService _apiService;

    public ConcertViewModel(ApiService apiService)
    {
        _apiService = apiService;
    }

    [ObservableProperty]
    private ObservableCollection<Concert> concerts = [];

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string? errorMessage;

    [RelayCommand]
    private async Task SelectConcertAsync(Concert? concert)
    {
        if (concert is null)
            return;

        await Shell.Current.GoToAsync(nameof(PerformancePage), new Dictionary<string, object>
            {
                ["SelectedConcert"] = concert
            });
    }

    [RelayCommand]
    private async Task LoadConcertsAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var concertsFromApi = await _apiService.GetConcertsAsync();

            Concerts = new ObservableCollection<Concert>(concertsFromApi.Select(dto => new Concert
                {
                    Id = dto.Id,
                    Title = dto.Title,
                    Description = dto.Description,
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
}
