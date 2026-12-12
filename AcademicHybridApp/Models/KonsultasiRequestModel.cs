// ============================================================================
// PENJELASAN FILE: Models/KonsultasiRequestModel.cs
// [BAGIAN 2: HybridApp]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Body pengajuan konsultasi (POST /api/konsultasi) dan payload antrean
//   offline. Dipakai juga untuk mengirim ulang saat sinkronisasi.
//
//   JadwalKonsultasiId .. jadwal yang dipilih (wajib > 0)
//   MahasiswaId ......... mahasiswa pengaju (wajib > 0)
//   Topik ............... wajib, maks 150
//   Deskripsi ........... wajib, maks 1000
// ============================================================================
using System.ComponentModel.DataAnnotations;

namespace AcademicHybridApp.Models;

public class KonsultasiRequestModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Jadwal konsultasi wajib dipilih.")]
    public int JadwalKonsultasiId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Mahasiswa wajib dipilih.")]
    public int MahasiswaId { get; set; }

    [Required(ErrorMessage = "Topik wajib diisi.")]
    [MaxLength(150, ErrorMessage = "Topik maksimal 150 karakter.")]
    public string Topik { get; set; } = "";

    [Required(ErrorMessage = "Deskripsi wajib diisi.")]
    [MaxLength(1000, ErrorMessage = "Deskripsi maksimal 1000 karakter.")]
    public string Deskripsi { get; set; } = "";
}