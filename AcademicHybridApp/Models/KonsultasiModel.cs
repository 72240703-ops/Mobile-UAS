// ============================================================================
// PENJELASAN FILE: Models/KonsultasiModel.cs         [BAGIAN 2: HybridApp]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Representasi konsultasi di frontend (respons API). Memuat data jadwal,
//   dosen, mahasiswa, status, alasan penolakan, catatan dosen, dan check-in
//   supaya halaman detail cukup satu request.
// ============================================================================
namespace AcademicHybridApp.Models;

public class KonsultasiModel
{
    public int KonsultasiId { get; set; }
    public int JadwalKonsultasiId { get; set; }

    public DateOnly TanggalJadwal { get; set; }
    public TimeOnly JamMulai { get; set; }
    public TimeOnly JamSelesai { get; set; }
    public string Metode { get; set; } = "";
    public string Lokasi { get; set; } = "";

    public int DosenId { get; set; }
    public string NamaDosen { get; set; } = "";

    public int MahasiswaId { get; set; }
    public string NamaMahasiswa { get; set; } = "";
    public string Nim { get; set; } = "";

    public string Topik { get; set; } = "";
    public string Deskripsi { get; set; } = "";
    public DateTime TanggalPengajuan { get; set; }
    public string StatusKonsultasi { get; set; } = "";

    public string? AlasanPenolakan { get; set; }
    public string? CatatanDosen { get; set; }

    public DateTime? WaktuCheckIn { get; set; }
    public double? LatitudeCheckIn { get; set; }
    public double? LongitudeCheckIn { get; set; }
    public double? AkurasiLokasi { get; set; }
}