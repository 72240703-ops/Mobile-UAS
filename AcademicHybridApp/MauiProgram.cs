// ============================================================================
// PENJELASAN FILE: MauiProgram.cs                     [BAGIAN 2: AcademicHybridApp]
// Sumber penjelasan: penjelasanmobile.docx
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Entry point MAUI app. Setup semua service.
//
//   CreateMauiApp() ................. method utama yang dipanggil saat app start
//   MauiApp.CreateBuilder() .......... builder untuk konfigurasi MAUI
//   UseMauiApp<App>() ............... set class App sebagai root
//   ConfigureFonts(...) ............. daftarkan font OpenSans
//   AddMauiBlazorWebView() .......... aktifkan Blazor Hybrid (Blazor di dalam MAUI)
//   AddBlazorWebViewDeveloperTools() . dev tools, hanya di DEBUG
//   HttpClient (Singleton) .......... BaseAddress http://localhost:5080/,
//                                     Timeout 10 detik.
//                                     -> di emulator Android ganti ke http://10.0.2.2:5080/
//   AddSingleton<DosenService> ...... daftarkan service sebagai singleton
//   AddSingleton<MahasiswaService>
//   AddSingleton<NotifikasiService>
//   builder.Build() .................. hasilkan instance MauiApp
//
//   Hubungan dengan backend: MauiProgram.cs menyiapkan HttpClient untuk
//   menemukan Program.cs (AcademicApi) di http://localhost:5080/.
// ============================================================================
using AcademicHybridApp.Data;
using AcademicHybridApp.Services;
using Microsoft.EntityFrameworkCore;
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

        string alamatApi = DeviceInfo.Platform == DevicePlatform.Android
                        ? "http://10.0.2.2:5080/"    // Android Emulator -> localhost PC
                        : "http://localhost:5080/";  // Windows Machine

        // Satu instance HttpClient dipakai bersama (singleton).
        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri(alamatApi),   // semua URL relatif di service akan ditambah prefix ini
            Timeout = TimeSpan.FromSeconds(10)
        });

        // Service dipakai lintas halaman, jadi didaftarkan sebagai singleton.
        builder.Services.AddSingleton<DosenService>();
        builder.Services.AddSingleton<MahasiswaService>();
        builder.Services.AddSingleton<NotifikasiService>();

        // ===== Modul akhir semester (PDF) =====
        // Sesi pengguna aktif (mode demo) di Preferences.Default.
        builder.Services.AddSingleton<SesiService>();

        // API jadwal & konsultasi.
        builder.Services.AddSingleton<JadwalKonsultasiService>();
        builder.Services.AddSingleton<KonsultasiService>();

        // Offline storage: SQLite lokal (cache, draft, antrean) + Preferences.
        string pathLokal = Path.Combine(FileSystem.AppDataDirectory, "akademik_local.db");
        builder.Services.AddDbContextFactory<LokalDbContext>(options =>
            options.UseSqlite($"Data Source={pathLokal}"));

        builder.Services.AddSingleton<LocalStorageService>();
        builder.Services.AddSingleton<SinkronService>();
        builder.Services.AddSingleton<KoneksiService>();

        // ===== TAMBAHAN KITA (selesai) =====

        return builder.Build();
    }
}
