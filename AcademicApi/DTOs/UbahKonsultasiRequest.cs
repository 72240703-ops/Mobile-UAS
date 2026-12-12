// ============================================================================
// PENJELASAN FILE: DTOs/UbahKonsultasiRequest.cs         [BAGIAN 1: AcademicApi]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Body request PUT /api/konsultasi/{id} untuk mengubah topik/deskripsi
//   sebelum permohonan disetujui. Jadwal dan mahasiswa tidak bisa diubah
//   di sini (sudah menetap saat permohonan dibuat), jadi DTO ini hanya
//   memuat Topik dan Deskripsi.
// ============================================================================
using System.ComponentModel.DataAnnotations;

namespace AcademicApi.DTOs;

public class UbahKonsultasiRequest
{
    [Required(ErrorMessage = "Topik wajib diisi.")]
    [MaxLength(150, ErrorMessage = "Topik maksimal 150 karakter.")]
    public string Topik { get; set; } = "";

    [Required(ErrorMessage = "Deskripsi wajib diisi.")]
    [MaxLength(1000, ErrorMessage = "Deskripsi maksimal 1000 karakter.")]
    public string Deskripsi { get; set; } = "";
}