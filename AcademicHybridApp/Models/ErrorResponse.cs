namespace AcademicHybridApp.Models;

// Bentuk JSON error dari API: { "pesan": "..." }
public class ErrorResponse
{
    public string? Pesan { get; set; }
}
