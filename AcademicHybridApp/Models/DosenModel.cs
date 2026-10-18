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
