using System.Net.Http.Json;
using ConcertBooking.MAUI.DTOs;

namespace ConcertBooking.MAUI.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // GET: api/Concert
    public async Task<List<ConcertDto>> GetConcertsAsync(CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<List<ConcertDto>>("api/Concert", cancellationToken) ?? [];
    }

    // GET: api/Performance
    // GET: api/Performance?concertId=1
    public async Task<List<PerformanceDto>> GetPerformancesAsync(int? concertId = null, CancellationToken cancellationToken = default)
    {
        var url = concertId.HasValue ? $"api/Performance?concertId={concertId.Value}" : "api/Performance";

        return await _httpClient.GetFromJsonAsync<List<PerformanceDto>>(url, cancellationToken) ?? [];
    }

    // GET: api/Booking
    public async Task<List<BookingDto>> GetBookingsAsync(CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<List<BookingDto>>("api/Booking", cancellationToken) ?? [];
    }

    // POST: api/Booking
    public async Task<BookingDto> CreateBookingAsync(CreateBookingDto booking, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync("api/Booking", booking, cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<BookingDto>(cancellationToken: cancellationToken);

        return result ?? throw new InvalidOperationException("The API returned an empty booking response.");
    }

    // DELETE: api/Booking/{id}
    public async Task CancelBookingAsync(int bookingId, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.DeleteAsync($"api/Booking/{bookingId}", cancellationToken);

        response.EnsureSuccessStatusCode();
    }
}
