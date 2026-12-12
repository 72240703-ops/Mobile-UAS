// ============================================================================
// PENJELASAN FILE: Services/DosenService.cs           [BAGIAN 2: AcademicHybridApp]
// Sumber penjelasan: penjelasanmobile.docx
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Pembungkus HttpClient untuk endpoint api/dosen.
//   Semua HTTP request dosen lewat sini.
//
//   private readonly HttpClient _http ....... client HTTP (BaseAddress sudah diset
//                                             di MauiProgram.cs)
//   Constructor(HttpClient http) ........... dependency injection
//   GetAllAsync(cari)  GET  api/dosen  /  api/dosen?cari=...
//   GetByIdAsync(id)   GET  api/dosen/{id}
//   TambahAsync(...)   POST api/dosen
//   UbahAsync(id,..)   PUT  api/dosen/{id}
//   HapusAsync(id)     DELETE api/dosen/{id}
//
//   Pola penanganan error (sama di semua method):
//     try   -> kirim request, cek IsSuccessStatusCode, parse JSON
//     catch -> API mati/tidak terjangkau: return ApiResult.Gagal(PesanApiMati)
// ============================================================================
using System.Net.Http.Json;
using AcademicHybridApp.Models;

namespace AcademicHybridApp.Services;

public class DosenService
{
    private readonly HttpClient _http;

    public DosenService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ApiResult<List<DosenModel>>> GetAllAsync(string? cari = null)
    {
        try
        {
            string url = string.IsNullOrWhiteSpace(cari)
                ? "api/dosen"
                : $"api/dosen?cari={Uri.EscapeDataString(cari)}";

            var response = await _http.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return ApiResult<List<DosenModel>>.Gagal(
                    await ApiHelper.BacaPesanErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<List<DosenModel>>();
            return ApiResult<List<DosenModel>>.Ok(data ?? new List<DosenModel>());
        }
        catch (Exception)
        {
            return ApiResult<List<DosenModel>>.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult<DosenModel>> GetByIdAsync(int id)
    {
        try
        {
            var response = await _http.GetAsync($"api/dosen/{id}");
            if (!response.IsSuccessStatusCode)
                return ApiResult<DosenModel>.Gagal(
                    await ApiHelper.BacaPesanErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<DosenModel>();
            return ApiResult<DosenModel>.Ok(data!);
        }
        catch (Exception)
        {
            return ApiResult<DosenModel>.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult> TambahAsync(DosenModel dosen)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/dosen", dosen);
            if (!response.IsSuccessStatusCode)
                return ApiResult.Gagal(await ApiHelper.BacaPesanErrorAsync(response));

            return ApiResult.Ok("Data dosen berhasil ditambahkan.");
        }
        catch (Exception)
        {
            return ApiResult.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult> UbahAsync(int id, DosenModel dosen)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"api/dosen/{id}", dosen);
            if (!response.IsSuccessStatusCode)
                return ApiResult.Gagal(await ApiHelper.BacaPesanErrorAsync(response));

            return ApiResult.Ok("Data dosen berhasil diperbarui.");
        }
        catch (Exception)
        {
            return ApiResult.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult> HapusAsync(int id)
    {
        try
        {
            var response = await _http.DeleteAsync($"api/dosen/{id}");
            if (!response.IsSuccessStatusCode)
                return ApiResult.Gagal(await ApiHelper.BacaPesanErrorAsync(response));

            return ApiResult.Ok("Data dosen berhasil dihapus.");
        }
        catch (Exception)
        {
            return ApiResult.Gagal(ApiHelper.PesanApiMati);
        }
    }
}
