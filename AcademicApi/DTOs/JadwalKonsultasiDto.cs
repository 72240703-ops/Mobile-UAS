// ============================================================================
// PENJELASAN FILE: DTOs/JadwalKonsultasiDto.cs           [BAGIAN 1: AcademicApi]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Respons API untuk jadwal konsultasi. Nama dosen disertakan lewat proyeksi
//   LINQ, jadi tidak ada navigation property yang menyebabkan JSON berulang.
//
//   JadwalKonsultasiId .......... id jadwal
//   DosenId / NamaDosen ......... dosen pemilik jadwal (NamaDosen hanya display)
//   Tanggal / JamMulai / JamSelesai ... jadwal (DateOnly / TimeOnly)
//   Metode ...................... TatapMuka atau Online
//   Lokasi / Keterangan ......... ruang/tautan dan catatan opsional
//   StatusJadwal ................ Tersedia / Dipesan / Dibatalkan
//   SudahDipesan ................ true bila sudah ada mahasiswa yang meminta
//   (StatusJadwal == Dipesan); dipakai frontend untuk menampilkan state.
// ============================================================================
namespace AcademicApi.DTOs;

public class JadwalKonsultasiDto
{
    public int JadwalKonsultasiId { get; set; }
    public int DosenId { get; set; }
    public string NamaDosen { get; set; } = "";
    public DateOnly Tanggal { get; set; }
    public TimeOnly JamMulai { get; set; }
    public TimeOnly JamSelesai { get; set; }
    public string Metode { get; set; } = "";
    public string Lokasi { get; set; } = "";
    public string? Keterangan { get; set; }
    public string StatusJadwal { get; set; } = "";
    public bool SudahDipesan { get; set; }
}