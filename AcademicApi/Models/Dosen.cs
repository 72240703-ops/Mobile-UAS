// ============================================================================
// PENJELASAN FILE: Models/Dosen.cs                      [BAGIAN 1: AcademicApi]
// Sumber penjelasan: penjelasanmobile.docx
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Ini adalah "representasi" tabel Dosens di kode C#.
//   Setiap properti = satu kolom di database.
//
//   using System.ComponentModel.DataAnnotations ......... import untuk validasi
//   namespace AcademicApi.Models ...................... namespace model (entity)
//   public class Dosen ............................... representasi tabel Dosens di database
//   DosenId .......................................... primary key
//   [Required, MaxLength(20)]  Nidn .................. NIDN: wajib, maks 20 karakter
//   [Required, MaxLength(100)] NamaDosen ............. nama: wajib, maks 100 karakter
//   [Required, MaxLength(100)] Email ................. email: wajib, maks 100 karakter
//   [Required, MaxLength(100)] Prodi ................. prodi: wajib, maks 100 karakter
//   List<Mahasiswa> Mahasiswas ....................... navigation property: daftar mahasiswa
//                                                    yang diampu dosen ini
// ============================================================================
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

    public List<JadwalKonsultasi> JadwalKonsultasis { get; set; } = new();
}
