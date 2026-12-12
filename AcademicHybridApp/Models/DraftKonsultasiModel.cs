// ============================================================================
// PENJELASAN FILE: Models/DraftKonsultasiModel.cs       [BAGIAN 2: HybridApp]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   DTO draft lokal untuk halaman Draft Offline (tanpa bergantung pada EF).
// ============================================================================
namespace AcademicHybridApp.Models;

public class DraftKonsultasiModel
{
    public int JadwalKonsultasiId { get; set; }
    public string Topik { get; set; } = "";
    public string Deskripsi { get; set; } = "";
    public DateTime Diperbarui { get; set; }
}