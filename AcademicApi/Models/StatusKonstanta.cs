// ============================================================================
// PENJELASAN FILE: Models/StatusKonstanta.cs             [BAGIAN 1: AcademicApi]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Konstanta status/metode supaya nilai yang tersimpan di database konsisten
//   dan tidak salah ketik di controller maupun halaman Blazor.
//
//   StatusJadwalConst ........... Tersedia / Dipesan / Dibatalkan
//   StatusKonsultasiConst ....... Diajukan / Disetujui / Ditolak / Selesai / Dibatalkan
//   MetodeConst ................. TatapMuka / Online
//
// Perpindahan status yang diizinkan (sesuasi PDF poin 4.3):
//   Diajukan -> Disetujui | Ditolak | Dibatalkan
//   Disetujui -> Selesai | Dibatalkan
//   Selesai, Ditolak, Dibatalkan bersifat final.
// ============================================================================
namespace AcademicApi.Models;

public static class StatusJadwalConst
{
    public const string Tersedia = "Tersedia";
    public const string Dipesan = "Dipesan";
    public const string Dibatalkan = "Dibatalkan";
}

public static class StatusKonsultasiConst
{
    public const string Diajukan = "Diajukan";
    public const string Disetujui = "Disetujui";
    public const string Ditolak = "Ditolak";
    public const string Selesai = "Selesai";
    public const string Dibatalkan = "Dibatalkan";
}

public static class MetodeConst
{
    public const string TatapMuka = "TatapMuka";
    public const string Online = "Online";
}

public static class MetodeHelper
{
    public static bool Valid(string? metode) =>
        metode == MetodeConst.TatapMuka || metode == MetodeConst.Online;

    public static bool IsTatapMuka(string? metode) =>
        string.Equals(metode, MetodeConst.TatapMuka, StringComparison.OrdinalIgnoreCase);
}