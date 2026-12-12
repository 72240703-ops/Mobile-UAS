// ============================================================================
// PENJELASAN FILE: DTOs/SelesaikanRequest.cs             [BAGIAN 1: AcademicApi]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Body request PUT /api/konsultasi/{id}/selesaikan.
//   CatatanDosen opsional (nullable) pada level DTO; wajib secara alur
//   pada halaman dosen, tetapi API menerima body kosong agar tidak membatasi
//   klien lain.
// ============================================================================
namespace AcademicApi.DTOs;

public class SelesaikanRequest
{
    public string? CatatanDosen { get; set; }
}