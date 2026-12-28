using Microsoft.Extensions.Logging;
using Laboration_2_Rasmus_Serrestam;
using ConcertBooking.MAUI.Services;
using ConcertBooking.MAUI.ViewModels;
using ConcertBooking.MAUI.Views;

namespace ConcertBooking.MAUI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

#if ANDROID
            builder.Services.AddSingleton(new HttpClient{BaseAddress = new Uri("http://10.0.2.2:5148/") });
#else
            builder.Services.AddSingleton(new HttpClient{BaseAddress = new Uri("https://localhost:7237/")});
#endif

            builder.Services.AddSingleton<ApiService>();

            builder.Services.AddTransient<ConcertViewModel>();
            builder.Services.AddTransient<ConcertPage>();

            builder.Services.AddTransient<PerformanceViewModel>();
            builder.Services.AddTransient<PerformancePage>();

            builder.Services.AddTransient<BookingViewModel>();
            builder.Services.AddTransient<BookingPage>();

            builder.Services.AddTransient<PerformanceBookingsViewModel>();
            builder.Services.AddTransient<PerformanceBookingsPage>();

            return builder.Build();
        }
    }
}
