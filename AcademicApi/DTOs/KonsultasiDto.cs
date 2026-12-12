// ============================================================================
// PENJELASAN FILE: DTOs/KonsultasiDto.cs                 [BAGIAN 1: AcademicApi]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Respons API untuk konsultasi. Semua data yang ditampilkan mahasiswa/dosen
//   (jadwal, mahasiswa, dosen, status, alasan penolakan, catatan, check-in)
//   dikirim dalam satu objek supaya frontend hanya butuh satu request.
//
//   Semua field nama/teks hasil proyeksi LINQ, bukan navigation property,
//   sehingga JSON tidak berulang (poin 5: "menghindari perulangan objek JSON").
// ============================================================================
namespace AcademicApi.DTOs;

public class KonsultasiDto
{
    public int KonsultasiId { get; set; }
    public int JadwalKonsultasiId { get; set; }

    // Data jadwal
    public DateOnly TanggalJadwal { get; set; }
    public TimeOnly JamMulai { get; set; }
    public TimeOnly JamSelesai { get; set; }
    public string Metode { get; set; } = "";
    public string Lokasi { get; set; } = "";

    // Data dosen
    public int DosenId { get; set; }
    public string NamaDosen { get; set; } = "";

    // Data mahasiswa
    public int MahasiswaId { get; set; }
    public string NamaMahasiswa { get; set; } = "";
    public string Nim { get; set; } = "";

    // Data permohonan
    public string Topik { get; set; } = "";
    public string Deskripsi { get; set; } = "";
    public DateTime TanggalPengajuan { get; set; }
    public string StatusKonsultasi { get; set; } = "";
    public string? AlasanPenolakan { get; set; }
    public string? CatatanDosen { get; set; }

    // Check-in
    public DateTime? WaktuCheckIn { get; set; }
    public double? LatitudeCheckIn { get; set; }
    public double? LongitudeCheckIn { get; set; }
    public double? AkurasiLokasi { get; set; }
}