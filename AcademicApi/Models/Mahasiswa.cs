// ============================================================================
// PENJELASAN FILE: Models/Mahasiswa.cs                  [BAGIAN 1: AcademicApi]
// Sumber penjelasan: penjelasanmobile.docx
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Representasi tabel Mahasiswas di kode C#.
//   Setiap properti = satu kolom di database.
//
//   using System.ComponentModel.DataAnnotations ......... import untuk validasi
//   namespace AcademicApi.Models ...................... namespace model (entity)
//   public class Mahasiswa ........................... representasi tabel Mahasiswas
//   MahasiswaId ...................................... primary key
//   [Required, MaxLength(20)]  Nim .................. NIM: wajib, maks 20 karakter
//   [Required, MaxLength(100)] NamaMahasiswa ......... nama: wajib, maks 100 karakter
//   [Required, MaxLength(100)] Email ................. email: wajib, maks 100 karakter
//   Angkatan ......................................... tahun angkatan
//   DosenId .......................................... foreign key ke tabel Dosen
//   Dosen? (nullable) ................................ navigation property: data dosen wali
// ============================================================================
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

    public List<Konsultasi> Konsultasis { get; set; } = new();
}
