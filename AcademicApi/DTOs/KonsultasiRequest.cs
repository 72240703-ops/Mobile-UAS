// ============================================================================
// PENJELASAN FILE: DTOs/KonsultasiRequest.cs             [BAGIAN 1: AcademicApi]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Body request POST /api/konsultasi (mengajukan) dan PUT /api/konsultasi/{id}
//   (mengubah topik/deskripsi saat status Diajukan).
//
//   JadwalKonsultasiId .. jadwal yang dipilih mahasiswa
//   MahasiswaId ......... mahasiswa yang mengajukan (dosen wali harus pemilik jadwal)
//   Topik ............... wajib, maks 150
//   Deskripsi ........... wajib, maks 1000
// ============================================================================
using System.ComponentModel.DataAnnotations;

namespace AcademicApi.DTOs;

public class KonsultasiRequest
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