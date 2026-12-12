// ============================================================================
// PENJELASAN FILE: Models/Konsultasi.cs                  [BAGIAN 1: AcademicApi]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Representasi tabel Konsultasis di database (EF Core).
//   Satu konsultasi menautkan satu JadwalKonsultasi dan satu Mahasiswa.
//
//   KonsultasiId ............... primary key, auto increment
//   JadwalKonsultasiId ......... foreign key ke JadwalKonsultasi (unik: 1..0..1)
//   MahasiswaId ................ foreign key ke Mahasiswa
//   Topik ...................... wajib, maks 150 karakter
//   Deskripsi .................. wajib, maks 1.000 karakter
//   TanggalPengajuan ........... diisi server saat permohonan dibuat
//   StatusKonsultasi ........... Diajukan / Disetujui / Ditolak / Selesai / Dibatalkan
//   AlasanPenolakan ............ wajib bila status Ditolak
//   CatatanDosen ............... diisi dosen setelah konsultasi
//   WaktuCheckIn ............... diisi saat mahasiswa check-in
//   Latitude/Longitude/Akurasi .. lokasi check-in (koordinat asli dari perangkat)
// ============================================================================
using System.ComponentModel.DataAnnotations;

namespace AcademicApi.Models;

public class Konsultasi
{
    public int KonsultasiId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Jadwal konsultasi wajib dipilih.")]
    public int JadwalKonsultasiId { get; set; }

    public JadwalKonsultasi? Jadwal { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Mahasiswa wajib dipilih.")]
    public int MahasiswaId { get; set; }

    public Mahasiswa? Mahasiswa { get; set; }

    [Required(ErrorMessage = "Topik wajib diisi.")]
    [MaxLength(150, ErrorMessage = "Topik maksimal 150 karakter.")]
    public string Topik { get; set; } = "";

    [Required(ErrorMessage = "Deskripsi wajib diisi.")]
    [MaxLength(1000, ErrorMessage = "Deskripsi maksimal 1000 karakter.")]
    public string Deskripsi { get; set; } = "";

    public DateTime TanggalPengajuan { get; set; }

    [Required(ErrorMessage = "Status konsultasi wajib diisi.")]
    [MaxLength(20, ErrorMessage = "Status konsultasi maksimal 20 karakter.")]
    public string StatusKonsultasi { get; set; } = StatusKonsultasiConst.Diajukan;

    [MaxLength(500, ErrorMessage = "Alasan penolakan maksimal 500 karakter.")]
    public string? AlasanPenolakan { get; set; }

    [MaxLength(1000, ErrorMessage = "Catatan dosen maksimal 1000 karakter.")]
    public string? CatatanDosen { get; set; }

    public DateTime? WaktuCheckIn { get; set; }
    public double? LatitudeCheckIn { get; set; }
    public double? LongitudeCheckIn { get; set; }
    public double? AkurasiLokasi { get; set; }
}