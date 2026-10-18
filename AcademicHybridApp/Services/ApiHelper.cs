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
