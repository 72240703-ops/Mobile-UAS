using System.Net.Http.Json;
using AcademicHybridApp.Models;

namespace AcademicHybridApp.Services;

public class MahasiswaService
{
    private readonly HttpClient _http;

    public MahasiswaService(HttpClient http)
    {
        _http = http;
    }

    // cari (opsional)     : filter berdasarkan NIM atau nama mahasiswa
    // dosenId (opsional)  : filter berdasarkan dosen wali
    // angkatan (opsional) : filter berdasarkan angkatan
    public async Task<ApiResult<List<MahasiswaModel>>> GetAllAsync(
        string? cari = null, int? dosenId = null, int? angkatan = null)
    {
        try
        {
            var param = new List<string>();

            if (!string.IsNullOrWhiteSpace(cari))
                param.Add($"cari={Uri.EscapeDataString(cari)}");
            if (dosenId.HasValue && dosenId.Value > 0)
                param.Add($"dosenId={dosenId.Value}");
            if (angkatan.HasValue && angkatan.Value > 0)
                param.Add($"angkatan={angkatan.Value}");

            string url = param.Count == 0
                ? "api/mahasiswa"
                : $"api/mahasiswa?{string.Join("&", param)}";

            var response = await _http.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return ApiResult<List<MahasiswaModel>>.Gagal(
                    await ApiHelper.BacaPesanErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<List<MahasiswaModel>>();
            return ApiResult<List<MahasiswaModel>>.Ok(data ?? new List<MahasiswaModel>());
        }
        catch (Exception)
        {
            return ApiResult<List<MahasiswaModel>>.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult<MahasiswaModel>> GetByIdAsync(int id)
    {
        try
        {
            var response = await _http.GetAsync($"api/mahasiswa/{id}");
            if (!response.IsSuccessStatusCode)
                return ApiResult<MahasiswaModel>.Gagal(
                    await ApiHelper.BacaPesanErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<MahasiswaModel>();
            return ApiResult<MahasiswaModel>.Ok(data!);
        }
        catch (Exception)
        {
            return ApiResult<MahasiswaModel>.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult> TambahAsync(MahasiswaModel mahasiswa)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/mahasiswa", mahasiswa);
            if (!response.IsSuccessStatusCode)
                return ApiResult.Gagal(await ApiHelper.BacaPesanErrorAsync(response));

            return ApiResult.Ok("Data mahasiswa berhasil ditambahkan.");
        }
        catch (Exception)
        {
            return ApiResult.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult> UbahAsync(int id, MahasiswaModel mahasiswa)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"api/mahasiswa/{id}", mahasiswa);
            if (!response.IsSuccessStatusCode)
                return ApiResult.Gagal(await ApiHelper.BacaPesanErrorAsync(response));

            return ApiResult.Ok("Data mahasiswa berhasil diperbarui.");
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
            var response = await _http.DeleteAsync($"api/mahasiswa/{id}");
            if (!response.IsSuccessStatusCode)
                return ApiResult.Gagal(await ApiHelper.BacaPesanErrorAsync(response));

            return ApiResult.Ok("Data mahasiswa berhasil dihapus.");
        }
        catch (Exception)
        {
            return ApiResult.Gagal(ApiHelper.PesanApiMati);
        }
    }
}
