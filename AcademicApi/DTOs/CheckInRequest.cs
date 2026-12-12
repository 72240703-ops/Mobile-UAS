// ============================================================================
// PENJELASAN FILE: DTOs/CheckInRequest.cs                [BAGIAN 1: AcademicApi]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Body request POST /api/konsultasi/{id}/check-in.
//
//   WaktuCheckIn .... opsional; kalau tidak dikirim server memakai DateTime.Now.
//                     Format contoh: "2026-12-10T09:55:00+07:00"
//   Latitude ........ wajib, antara -90 dan 90
//   Longitude ....... wajib, antara -180 dan 180
//   AkurasiLokasi ... opsional; bila dikirim harus > 0 (meter)
// ============================================================================
using System.ComponentModel.DataAnnotations;

namespace AcademicApi.DTOs;

public class CheckInRequest
{
    public DateTime? WaktuCheckIn { get; set; }

    [Range(-90, 90, ErrorMessage = "Latitude harus antara -90 dan 90.")]
    public double Latitude { get; set; }

    [Range(-180, 180, ErrorMessage = "Longitude harus antara -180 dan 180.")]
    public double Longitude { get; set; }

    [Range(0.001, double.MaxValue, ErrorMessage = "Akurasi lokasi harus lebih dari 0.")]
    public double? AkurasiLokasi { get; set; }
}