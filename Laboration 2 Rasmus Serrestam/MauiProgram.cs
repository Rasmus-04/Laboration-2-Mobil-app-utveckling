using Microsoft.Extensions.Logging;
using ConcertBooking.MAUI.Services;

namespace Laboration_2_Rasmus_Serrestam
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

            builder.Services.AddSingleton(new HttpClient{BaseAddress = new Uri("https://localhost:7237/")});

            builder.Services.AddSingleton<ApiService>();

            return builder.Build();
        }
    }
}
