using System.ComponentModel.DataAnnotations;

namespace AcademicApi.Models;

public class Dosen
{
    public int DosenId { get; set; }

    [Required, MaxLength(20)]
    public string Nidn { get; set; } = "";

    [Required, MaxLength(100)]
    public string NamaDosen { get; set; } = "";

    [Required, MaxLength(100)]
    public string Email { get; set; } = "";

    [Required, MaxLength(100)]
    public string Prodi { get; set; } = "";

    public List<Mahasiswa> Mahasiswas { get; set; } = new();
}
