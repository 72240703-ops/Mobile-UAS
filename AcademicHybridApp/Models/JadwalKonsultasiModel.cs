// ============================================================================
// PENJELASAN FILE: Models/JadwalKonsultasiModel.cs   [BAGIAN 2: HybridApp]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Representasi jadwal konsultasi di frontend. Dipakai untuk menampilkan
//   daftar/detail dan untuk form tambah/ubah (tanggal/jam tipe DateOnly/TimeOnly
//   agar terikat ke InputDate/InputTime).
//
//   Tanggal / JamMulai / JamSelesai memakai tipe nullable pada form karena
//   [Required] pada tipe nullable akan menolak nilai yang belum dikirim.
//   IValidatableObject menolak jam selesai yang sama dengan jam mulai;
//   jam selesai yang lebih kecil dianggap jadwal lintas tengah malam.
// ============================================================================
using System.ComponentModel.DataAnnotations;

namespace AcademicHybridApp.Models;

public class JadwalKonsultasiModel : IValidatableObject
{
    public int JadwalKonsultasiId { get; set; }
    public int DosenId { get; set; }
    public string NamaDosen { get; set; } = "";

    [Required(ErrorMessage = "Tanggal wajib diisi.")]
    public DateOnly? Tanggal { get; set; }

    [Required(ErrorMessage = "Jam mulai wajib diisi.")]
    public TimeOnly? JamMulai { get; set; }

    [Required(ErrorMessage = "Jam selesai wajib diisi.")]
    public TimeOnly? JamSelesai { get; set; }

    [Required(ErrorMessage = "Metode wajib dipilih.")]
    public string Metode { get; set; } = "TatapMuka";

    [Required(ErrorMessage = "Lokasi wajib diisi.")]
    [MaxLength(200, ErrorMessage = "Lokasi maksimal 200 karakter.")]
    public string Lokasi { get; set; } = "";

    [MaxLength(300, ErrorMessage = "Keterangan maksimal 300 karakter.")]
    public string? Keterangan { get; set; }

    public string StatusJadwal { get; set; } = "Tersedia";
    public bool SudahDipesan { get; set; }

    // Validasi silang: jam yang sama berarti durasi nol. Jam selesai yang
    // lebih kecil diperbolehkan untuk jadwal yang melewati tengah malam.
    public IEnumerable<ValidationResult> Validate(ValidationContext _)
    {
        if (JamMulai.HasValue && JamSelesai.HasValue && JamSelesai == JamMulai)
            yield return new ValidationResult(
                "Jam selesai tidak boleh sama dengan jam mulai.",
                new[] { nameof(JamSelesai) });

        if (Tanggal.HasValue && Tanggal.Value < DateOnly.FromDateTime(DateTime.Now))
            yield return new ValidationResult(
                "Tanggal jadwal tidak boleh sudah lewat.",
                new[] { nameof(Tanggal) });

        if (Tanggal == DateOnly.FromDateTime(DateTime.Now) &&
            JamMulai.HasValue && JamMulai.Value <= TimeOnly.FromDateTime(DateTime.Now))
            yield return new ValidationResult(
                "Jam mulai hari ini harus masih tersedia.",
                new[] { nameof(JamMulai) });

        if (Metode is not ("TatapMuka" or "Online"))
            yield return new ValidationResult(
                "Pilih metode tatap muka atau online.",
                new[] { nameof(Metode) });

        if (string.IsNullOrWhiteSpace(Lokasi))
            yield return new ValidationResult(
                "Ruangan atau tautan wajib diisi.",
                new[] { nameof(Lokasi) });
    }
}
