using System.Net.Http;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConcertBooking.MAUI.DTOs;
using ConcertBooking.MAUI.Models;
using ConcertBooking.MAUI.Services;

namespace ConcertBooking.MAUI.ViewModels;

public partial class BookingViewModel : ObservableObject
{
    private readonly ApiService _apiService;

    public BookingViewModel(ApiService apiService)
    {
        _apiService = apiService;
    }

    [ObservableProperty]
    private Performance? selectedPerformance;

    [ObservableProperty]
    private string customerName = string.Empty;

    [ObservableProperty]
    private string customerEmail = string.Empty;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private string? successMessage;

    [ObservableProperty]
    private bool isBusy;

    [RelayCommand]
    private async Task CreateBookingAsync()
    {
        if (IsBusy)
            return;

        ErrorMessage = null;
        SuccessMessage = null;

        if (SelectedPerformance is null)
        {
            ErrorMessage = "Please select a performance.";
            return;
        }

        if (string.IsNullOrWhiteSpace(CustomerName))
        {
            ErrorMessage = "Please enter your name.";
            return;
        }

        if (string.IsNullOrWhiteSpace(CustomerEmail) || !Regex.IsMatch(CustomerEmail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            ErrorMessage = "Please enter a valid email address.";
            return;
        }

        try
        {
            IsBusy = true;

            var bookingDto = new CreateBookingDto
            {
                PerformanceId = SelectedPerformance.Id,
                CustomerName = CustomerName.Trim(),
                CustomerEmail = CustomerEmail.Trim()
            };

            await _apiService.CreateBookingAsync(bookingDto);
            SelectedPerformance.NumberOfBookings++;

            SuccessMessage = "Your booking was created successfully!";

            CustomerName = string.Empty;
            CustomerEmail = string.Empty;
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Could not connect to the API or create the booking.";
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
