using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConcertBooking.MAUI.Models;
using ConcertBooking.MAUI.Services;

namespace ConcertBooking.MAUI.ViewModels;

public partial class PerformanceBookingsViewModel : ObservableObject
{
    private readonly ApiService _apiService;

    public PerformanceBookingsViewModel(ApiService apiService)
    {
        _apiService = apiService;
    }

    [ObservableProperty]
    private Performance? selectedPerformance;

    [ObservableProperty]
    private Concert? selectedConcert;

    [ObservableProperty]
    private ObservableCollection<Booking> bookings = [];

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private string? successMessage;

    [RelayCommand]
    private async Task LoadBookingsAsync()
    {
        if (IsBusy || SelectedPerformance is null)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var bookingsFromApi = await _apiService.GetBookingsAsync();

            var filteredBookings = bookingsFromApi
                .Where(dto => dto.PerformanceId == SelectedPerformance.Id)
                .Select(dto => new Booking
                {
                    Id = dto.Id,
                    PerformanceId = dto.PerformanceId,
                    CustomerName = dto.CustomerName,
                    CustomerEmail = dto.CustomerEmail
                });

            Bookings = new ObservableCollection<Booking>(filteredBookings);

            SelectedPerformance.NumberOfBookings = Bookings.Count;
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Could not connect to the API.";
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "The request timed out.";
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
    private async Task RemoveBookingAsync(Booking? booking)
    {
        if (booking is null || IsBusy)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = null;
            SuccessMessage = null;

            await _apiService.CancelBookingAsync(booking.Id);

            Bookings.Remove(booking);

            if (SelectedPerformance is not null)
            {
                SelectedPerformance.NumberOfBookings = Bookings.Count;
            }

            SuccessMessage = "Booking removed successfully.";
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Could not remove the booking.";
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "The request timed out.";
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
