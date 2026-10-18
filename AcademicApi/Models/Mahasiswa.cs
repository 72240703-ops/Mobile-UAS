using System.ComponentModel.DataAnnotations;

namespace AcademicApi.Models;

public class Mahasiswa
{
    public int MahasiswaId { get; set; }

    [Required, MaxLength(20)]
    public string Nim { get; set; } = "";

    [Required, MaxLength(100)]
    public string NamaMahasiswa { get; set; } = "";

    [Required, MaxLength(100)]
    public string Email { get; set; } = "";

    public int Angkatan { get; set; }

    public int DosenId { get; set; }

    public Dosen? Dosen { get; set; }
}
