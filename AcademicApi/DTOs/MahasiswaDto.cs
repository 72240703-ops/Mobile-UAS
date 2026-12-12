// ============================================================================
// PENJELASAN FILE: DTOs/MahasiswaDto.cs                 [BAGIAN 1: AcademicApi]
// Sumber penjelasan: penjelasanmobile.docx
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Sama seperti DosenDto, tapi untuk mahasiswa. Ada satu field tambahan:
//   NamaDosenWali (hasil join, tidak ada di tabel).
//
//   using System.ComponentModel.DataAnnotations ......... namespace untuk validasi
//                                                        (Required, StringLength, Range, dll)
//   namespace AcademicApi.DTOs ........................ lokasi file ini dalam proyek
//   public class MahasiswaDto ......................... wadah data mahasiswa yang dikirim via API
//   MahasiswaId ...................................... ID mahasiswa (primary key)
//   [Required] + [StringLength(20)]  Nim ............. NIM wajib, maks 20 karakter
//   [Required] + [StringLength(100)] NamaMahasiswa ... nama wajib, maks 100 karakter
//   [Required] + [EmailAddress] + [StringLength(100)] Email .. email wajib & format valid
//   [Range(2020, 2026)] Angkatan ..................... angkatan dibatasi tahun 2020-2026
//   [Range(1, int.MaxValue)] DosenId ................. dosen wali wajib dipilih (tidak boleh 0)
//   NamaDosenWali (string?) .......................... nama dosen wali, hanya untuk display
//                                                    (tidak ada di tabel Mahasiswas)
// ============================================================================
using System.ComponentModel.DataAnnotations;

namespace AcademicApi.DTOs;

public class MahasiswaDto
{
    public int MahasiswaId { get; set; }

    [Required(ErrorMessage = "NIM wajib diisi.")]
    [StringLength(20, ErrorMessage = "NIM maksimal 20 karakter.")]
    public string Nim { get; set; } = "";

    [Required(ErrorMessage = "Nama mahasiswa wajib diisi.")]
    [StringLength(100, ErrorMessage = "Nama mahasiswa maksimal 100 karakter.")]
    public string NamaMahasiswa { get; set; } = "";

    [Required(ErrorMessage = "Email wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    [StringLength(100, ErrorMessage = "Email maksimal 100 karakter.")]
    public string Email { get; set; } = "";

    [Range(2020, 2026, ErrorMessage = "Angkatan harus antara 2020 sampai 2026.")]
    public int Angkatan { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Dosen wali wajib dipilih.")]
    public int DosenId { get; set; }

    public string? NamaDosenWali { get; set; }
}
