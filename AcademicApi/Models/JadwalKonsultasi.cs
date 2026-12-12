// ============================================================================
// PENJELASAN FILE: Models/JadwalKonsultasi.cs          [BAGIAN 1: AcademicApi]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Representasi tabel JadwalKonsultasis di database (EF Core).
//
//   JadwalKonsultasiId ........... primary key, auto increment
//   DosenId ...................... foreign key ke Dosen (dosen yang menawarkan jadwal)
//   Dosen ........................ navigation property ke Dosen
//   Tanggal ...................... DateOnly, wajib, tidak boleh lampau
//   JamMulai / JamSelesai ........ TimeOnly, wajib; selesai harus setelah mulai
//   Metode ....................... "TatapMuka" atau "Online"
//   Lokasi ....................... ruangan/tautan, maks 200 karakter
//   Keterangan ................... opsional, maks 300 karakter
//   StatusJadwal ................. "Tersedia", "Dipesan", atau "Dibatalkan"
//   Konsultasi ................... navigasi 0..1 ke Konsultasi (satu jadwal untuk
//                                 maksimal satu mahasiswa)
// ============================================================================
using System.ComponentModel.DataAnnotations;

namespace AcademicApi.Models;

public class JadwalKonsultasi
{
    public int JadwalKonsultasiId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Dosen wajib dipilih.")]
    public int DosenId { get; set; }

    public Dosen? Dosen { get; set; }

    [Required(ErrorMessage = "Tanggal wajib diisi.")]
    public DateOnly Tanggal { get; set; }

    [Required(ErrorMessage = "Jam mulai wajib diisi.")]
    public TimeOnly JamMulai { get; set; }

    [Required(ErrorMessage = "Jam selesai wajib diisi.")]
    public TimeOnly JamSelesai { get; set; }

    [Required(ErrorMessage = "Metode wajib dipilih.")]
    [MaxLength(20, ErrorMessage = "Metode maksimal 20 karakter.")]
    public string Metode { get; set; } = MetodeConst.TatapMuka;

    [Required(ErrorMessage = "Lokasi wajib diisi.")]
    [MaxLength(200, ErrorMessage = "Lokasi maksimal 200 karakter.")]
    public string Lokasi { get; set; } = "";

    [MaxLength(300, ErrorMessage = "Keterangan maksimal 300 karakter.")]
    public string? Keterangan { get; set; }

    [Required(ErrorMessage = "Status jadwal wajib diisi.")]
    [MaxLength(20, ErrorMessage = "Status jadwal maksimal 20 karakter.")]
    public string StatusJadwal { get; set; } = StatusJadwalConst.Tersedia;
}