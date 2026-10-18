using System.ComponentModel.DataAnnotations;

namespace AcademicApi.DTOs;

public class DosenDto
{
    public int DosenId { get; set; }

    [Required(ErrorMessage = "NIDN wajib diisi.")]
    [StringLength(20, ErrorMessage = "NIDN maksimal 20 karakter.")]
    public string Nidn { get; set; } = "";

    [Required(ErrorMessage = "Nama dosen wajib diisi.")]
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
