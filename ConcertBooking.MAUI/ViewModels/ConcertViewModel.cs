using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConcertBooking.MAUI.DTOs;
using ConcertBooking.MAUI.Services;

namespace ConcertBooking.MAUI.ViewModels;

public partial class ConcertViewModel : ObservableObject
{
    private readonly ApiService _apiService;

    public ConcertViewModel(ApiService apiService)
    {
        _apiService = apiService;
    }

    [ObservableProperty]
    private ObservableCollection<ConcertDto> concerts = [];

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string? errorMessage;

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

            Concerts = new ObservableCollection<ConcertDto>(concertsFromApi);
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
