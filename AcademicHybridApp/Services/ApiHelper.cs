// ============================================================================
// PENJELASAN FILE: Services/ApiHelper.cs              [BAGIAN 2: AcademicHybridApp]
// Sumber penjelasan: penjelasanmobile.docx
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Helper untuk membaca pesan error dari HTTP response.
//
//   using System.Net.Http.Json ......... utility untuk parse JSON
//   using AcademicHybridApp.Models ..... namespace model (ErrorResponse)
//   public static class ApiHelper ....... class static: tidak perlu di-instantiate
//   PesanApiMati (const string) ........ pesan default kalau API tidak bisa dihubungi
//   BacaPesanErrorAsync(response) ....... method untuk membaca pesan error dari response API
//     -> ReadFromJsonAsync<ErrorResponse>() : parse JSON dari response
//     -> kalau ada pesan -> return pesan error
//     -> kalau tidak bisa parse JSON -> pesan umum dengan kode status
// ============================================================================
using System.Net.Http.Json;
using AcademicHybridApp.Models;

namespace AcademicHybridApp.Services;

public static class ApiHelper
{
    public const string PesanApiMati =
        "API tidak dapat dihubungi. Pastikan backend (AcademicApi) sudah berjalan.";

    // Membaca pesan error dari balasan API
    public static async Task<string> BacaPesanErrorAsync(HttpResponseMessage response)
    {
        try
        {
            var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
            if (!string.IsNullOrWhiteSpace(error?.Pesan))
                return error.Pesan;
        }
        catch
        {
            // abaikan, pakai pesan umum di bawah
        }

        return $"Permintaan gagal (kode {(int)response.StatusCode}).";
    }
}
