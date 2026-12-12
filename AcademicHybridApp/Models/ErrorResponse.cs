// ============================================================================
// PENJELASAN FILE: Models/ErrorResponse.cs            [BAGIAN 2: AcademicHybridApp]
// Sumber penjelasan: penjelasanmobile.docx
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Mewakili format JSON error dari API: { "pesan": "..." }
//   Dipakai di ApiHelper untuk parse error response.
// ============================================================================
namespace AcademicHybridApp.Models;

// Bentuk JSON error dari API: { "pesan": "..." }
public class ErrorResponse
{
    public string? Pesan { get; set; }
}
