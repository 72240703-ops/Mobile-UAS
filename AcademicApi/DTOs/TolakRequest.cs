// ============================================================================
// PENJELASAN FILE: DTOs/TolakRequest.cs                  [BAGIAN 1: AcademicApi]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Body request PUT /api/konsultasi/{id}/tolak.
//   AlasanPenolakan wajib diisi (PDF: "AlasanPenolakan wajib jika ditolak").
// ============================================================================
using System.ComponentModel.DataAnnotations;

namespace AcademicApi.DTOs;

public class TolakRequest
{
    [Required(ErrorMessage = "Alasan penolakan wajib diisi.")]
    [MaxLength(500, ErrorMessage = "Alasan penolakan maksimal 500 karakter.")]
    public string AlasanPenolakan { get; set; } = "";
}