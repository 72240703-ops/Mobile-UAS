// ============================================================================
// PENJELASAN FILE: Services/KoneksiService.cs            [BAGIAN 2: HybridApp]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Menandai status koneksi aplikasi dengan mencoba GET api/dosen yang ringan.
//   Hasilnya dipakai indikator Online/Offline di halaman dashboard dan
//   halaman sinkronisasi (PDF poin 10 dan 8.3).
// ============================================================================
namespace AcademicHybridApp.Services;

public class KoneksiService
{
    public bool Online { get; private set; }

    public DateTime? DicepPada { get; private set; }

    public async Task<bool> PeriksaAsync(HttpClient http)
    {
        try
        {
            var response = await http.GetAsync("api/dosen");
            Online = response.IsSuccessStatusCode;
        }
        catch
        {
            Online = false;
        }

        DicepPada = DateTime.Now;
        return Online;
    }
}