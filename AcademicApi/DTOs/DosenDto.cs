// ============================================================================
// PENJELASAN FILE: DTOs/DosenDto.cs                      [BAGIAN 1: AcademicApi]
// Sumber penjelasan: penjelasanmobile.docx
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   DTO = Data Transfer Object. Ini adalah "wadah" khusus untuk mengirim data
//   lewat internet. Bedanya dengan Model: DTO tidak membawa data yang tidak perlu.
//
//   using System.ComponentModel.DataAnnotations ......... namespace untuk validasi
//                                                        (Required, StringLength, dll)
//   namespace AcademicApi.DTOs ........................ lokasi file ini dalam proyek
//   public class DosenDto ............................. wadah khusus kirim data dosen via API
//   DosenId .......................................... ID dosen (primary key), angka bulat
//   [Required] + [StringLength(20)]  Nidn ............ NIDN wajib, maks 20 karakter
//   [Required] + [StringLength(100)] NamaDosen ....... nama wajib, maks 100 karakter
//   [Required] + [EmailAddress] + [StringLength(100)] Email .. email wajib & format valid
//   [Required] + [StringLength(100)] Prodi ........... program studi wajib, maks 100 karakter
//
//   Kenapa DTO dipisah dari Model?
//     - Model punya data yang tidak perlu dikirim ke frontend (mis. List<Mahasiswa>)
//     - DTO murni untuk pertukaran data, tidak ada logika di dalamnya
//     - Validasi di DTO bisa beda dari Model (frontend lebih ketat)
//     - Contoh: MahasiswaDto punya NamaDosenWali yang tidak ada di tabel Mahasiswas
//     - Kalau digabung, setiap perubahan schema DB berpengaruh ke API contract
// ============================================================================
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
