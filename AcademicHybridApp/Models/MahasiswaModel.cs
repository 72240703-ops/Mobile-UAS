// ============================================================================
// PENJELASAN FILE: Models/MahasiswaModel.cs           [BAGIAN 2: AcademicHybridApp]
// Sumber penjelasan: penjelasanmobile.docx
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Representasi mahasiswa di frontend. Ada NamaDosenWali untuk display.
//
//   MahasiswaId ............. ID mahasiswa (primary key)
//   Nim ..................... [Required] + [RegularExpression(^\d+$)] ->
//                             NIM hanya boleh angka; + [StringLength(20)]
//   NamaMahasiswa ........... [Required] + [RegularExpression(^[a-zA-Z\s\.,'\-]+$)]
//                             -> hanya huruf, spasi, titik, koma, tanda petik
//   Email ................... [Required] + [EmailAddress] + [StringLength(100)]
//   Angkatan ................ [Range(2020, 2026)], default 2024
//   DosenId ................. [Range(1, int.MaxValue)] -> dosen wali wajib dipilih
//   NamaDosenWali (string?) . nama dosen wali, hanya untuk display (bukan input)
// ============================================================================
using System.ComponentModel.DataAnnotations;

namespace AcademicHybridApp.Models;

public class MahasiswaModel
{
    public int MahasiswaId { get; set; }

    [Required(ErrorMessage = "NIM wajib diisi.")]
    [RegularExpression(@"^\d+$", ErrorMessage = "NIM hanya boleh angka.")]
    [StringLength(20, ErrorMessage = "NIM maksimal 20 karakter.")]
    public string Nim { get; set; } = "";

    [Required(ErrorMessage = "Nama mahasiswa wajib diisi.")]
    [RegularExpression(@"^[a-zA-Z\s\.,'\-]+$", ErrorMessage = "Nama mahasiswa hanya boleh huruf, spasi, titik, koma, dan tanda petik.")]
    [StringLength(100, ErrorMessage = "Nama mahasiswa maksimal 100 karakter.")]
    public string NamaMahasiswa { get; set; } = "";

    [Required(ErrorMessage = "Email wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    [StringLength(100, ErrorMessage = "Email maksimal 100 karakter.")]
    public string Email { get; set; } = "";

    [Range(2020, 2026, ErrorMessage = "Angkatan harus antara 2020 sampai 2026.")]
    public int Angkatan { get; set; } = 2024;

    [Range(1, int.MaxValue, ErrorMessage = "Dosen wali wajib dipilih.")]
    public int DosenId { get; set; }

    public string? NamaDosenWali { get; set; }
}
