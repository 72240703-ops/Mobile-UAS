// ============================================================================
// PENJELASAN FILE: Models/AntreanSinkronisasiModel.cs
// [BAGIAN 2: HybridApp]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   DTO baris antrean sinkronisasi untuk halaman Sinkronisasi.
//   SyncStatus: Pending, Synced, atau Failed (PDF 8.4).
// ============================================================================
namespace AcademicHybridApp.Models;

public class AntreanSinkronisasiModel
{
    public int LocalId { get; set; }
    public string EntityType { get; set; } = "";
    public int EntityId { get; set; }
    public string Operation { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public string SyncStatus { get; set; } = "Pending";
    public int RetryCount { get; set; }
    public string? LastError { get; set; }
    public string? PayloadJson { get; set; }
}