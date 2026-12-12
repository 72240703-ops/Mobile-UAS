// ============================================================================
// PENJELASAN FILE: DTOs/JadwalKonsultasiRequest.cs       [BAGIAN 1: AcademicApi]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Body request POST/PUT api/jadwal-konsultasi.
//
//   DosenId ...... dosen yang menawarkan jadwal (wajib > 0)
//   Tanggal ...... DateOnly?; [Required] pada tipe nullable menangani field
//                  yang tidak dikirim (kosong) -> 400
//   JamMulai/ .... TimeOnly?; idem
//   Metode ....... "TatapMuka" atau "Online" (validasi di controller)
//   Lokasi ....... wajib, maks 200
//   Keterangan ... opsional, maks 300
// ============================================================================
using System.ComponentModel.DataAnnotations;

using AcademicApi.Models;

namespace AcademicApi.DTOs;

public class JadwalKonsultasiRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Dosen wajib dipilih.")]
    public int DosenId { get; set; }

    [Required(ErrorMessage = "Tanggal wajib diisi.")]
    public DateOnly? Tanggal { get; set; }

    [Required(ErrorMessage = "Jam mulai wajib diisi.")]
    public TimeOnly? JamMulai { get; set; }

    [Required(ErrorMessage = "Jam selesai wajib diisi.")]
    public TimeOnly? JamSelesai { get; set; }

    [Required(ErrorMessage = "Metode wajib dipilih.")]
    [MaxLength(20, ErrorMessage = "Metode maksimal 20 karakter.")]
    public string Metode { get; set; } = MetodeConst.TatapMuka;

    [Required(ErrorMessage = "Lokasi wajib diisi.")]
    [MaxLength(200, ErrorMessage = "Lokasi maksimal 200 karakter.")]
    public string Lokasi { get; set; } = "";

    [MaxLength(300, ErrorMessage = "Keterangan maksimal 300 karakter.")]
    public string? Keterangan { get; set; }
}