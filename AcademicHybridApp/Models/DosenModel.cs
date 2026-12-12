// ============================================================================
// PENJELASAN FILE: Models/DosenModel.cs               [BAGIAN 2: AcademicHybridApp]
// Sumber penjelasan: penjelasanmobile.docx
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Representasi dosen di frontend. Dipakai untuk form binding dan display tabel.
//   Validasi di sini LEBIH KETAT dari backend (ada RegularExpression untuk nama).
//
//   DosenId ................. ID dosen (primary key)
//   Nidn .................... [Required] + [StringLength(20)]
//   NamaDosen ............... [Required] + [StringLength(100)] +
//                             [RegularExpression(^[a-zA-Z\s\.,'\-]+$)]
//                             -> hanya huruf, spasi, titik, koma, tanda petik
//   Email ................... [Required] + [EmailAddress] + [StringLength(100)]
//   Prodi ................... [Required] + [StringLength(100)]
// ============================================================================
using System.ComponentModel.DataAnnotations;

namespace AcademicHybridApp.Models;

public class DosenModel
{
    public int DosenId { get; set; }

    [Required(ErrorMessage = "NIDN wajib diisi.")]
    [StringLength(20, ErrorMessage = "NIDN maksimal 20 karakter.")]
    public string Nidn { get; set; } = "";

    [Required(ErrorMessage = "Nama dosen wajib diisi.")]
    [RegularExpression(@"^[a-zA-Z\s\.,'\-]+$", ErrorMessage = "Nama dosen hanya boleh huruf, spasi, titik, koma, dan tanda petik.")]
    [StringLength(100, ErrorMessage = "Nama dosen maksimal 100 karakter.")]
    public string NamaDosen { get; set; } = "";

    [Required(ErrorMessage = "Email wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    [StringLength(100, ErrorMessage = "Email maksimal 100 karakter.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Program studi wajib diisi.")]
    [StringLength(100, ErrorMessage = "Program studi maksimal 100 karakter.")]
    public string Prodi { get; set; } = "";
}
