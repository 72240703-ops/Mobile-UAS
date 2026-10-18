using AcademicHybridApp.Services;
using Microsoft.Extensions.Logging;

namespace AcademicHybridApp;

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
            });

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        // ===== TAMBAHAN KITA (mulai) =====

        string alamatApi = "http://localhost:5080/";

        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri(alamatApi),
            Timeout = TimeSpan.FromSeconds(10)
        });

        builder.Services.AddSingleton<DosenService>();
        builder.Services.AddSingleton<MahasiswaService>();
        builder.Services.AddSingleton<NotifikasiService>();

        // ===== TAMBAHAN KITA (selesai) =====

        return builder.Build();
    }
}
