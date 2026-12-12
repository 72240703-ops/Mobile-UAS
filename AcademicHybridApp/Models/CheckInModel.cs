// ============================================================================
// PENJELASAN FILE: Models/CheckInModel.cs              [BAGIAN 2: HybridApp]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Body check-in: waktu, koordinat, dan akurasi dari Geolocation.
//   Dikirul ke POST /api/konsultasi/{id}/check-in dan disimpan sebagai
//   antrean offline bila API belum tersedia.
// ============================================================================
namespace AcademicHybridApp.Models;

public class CheckInModel
{
    // Disimpan juga di payload agar antrean offline dapat mengirim ulang
    // dengan identitas mahasiswa yang sama.
    public int? MahasiswaId { get; set; }
    public DateTime? WaktuCheckIn { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? AkurasiLokasi { get; set; }
}
