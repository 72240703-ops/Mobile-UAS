// ============================================================================
// PENJELASAN FILE: Services/JadwalKonsultasiService.cs  [BAGIAN 2: HybridApp]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Pembungkus HttpClient untuk endpoint jadwal konsultasi:
//     GET  api/jadwal-konsultasi
//     GET  api/jadwal-konsultasi/{id}
//     GET  api/dosen/{dosenId}/jadwal-konsultasi
//     GET  api/dosen/{dosenId}/jadwal-konsultasi/tersedia
//     POST api/jadwal-konsultasi
//     PUT  api/jadwal-konsultasi/{id}
//     DELETE api/jadwal-konsultasi/{id}
//
//   Pola error sama dengan service lain: exception -> ApiResult.Gagal
//   (PesangApiMati), status lain -> pesan dari API.
// ============================================================================
using System.Net.Http.Json;
using AcademicHybridApp.Models;

namespace AcademicHybridApp.Services;

public class JadwalKonsultasiService
{
    private readonly HttpClient _http;

    public JadwalKonsultasiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ApiResult<List<JadwalKonsultasiModel>>> GetAllAsync()
    {
        try
        {
            var response = await _http.GetAsync("api/jadwal-konsultasi");
            if (!response.IsSuccessStatusCode)
                return ApiResult<List<JadwalKonsultasiModel>>.Gagal(
                    await ApiHelper.BacaPesanErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<List<JadwalKonsultasiModel>>();
            return ApiResult<List<JadwalKonsultasiModel>>.Ok(data ?? new List<JadwalKonsultasiModel>());
        }
        catch
        {
            return ApiResult<List<JadwalKonsultasiModel>>.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult<JadwalKonsultasiModel>> GetByIdAsync(int id)
    {
        try
        {
            var response = await _http.GetAsync($"api/jadwal-konsultasi/{id}");
            if (!response.IsSuccessStatusCode)
                return ApiResult<JadwalKonsultasiModel>.Gagal(
                    await ApiHelper.BacaPesanErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<JadwalKonsultasiModel>();
            return ApiResult<JadwalKonsultasiModel>.Ok(data!);
        }
        catch
        {
            return ApiResult<JadwalKonsultasiModel>.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult<List<JadwalKonsultasiModel>>> GetByDosenAsync(int dosenId)
    {
        try
        {
            var response = await _http.GetAsync($"api/dosen/{dosenId}/jadwal-konsultasi");
            if (!response.IsSuccessStatusCode)
                return ApiResult<List<JadwalKonsultasiModel>>.Gagal(
                    await ApiHelper.BacaPesanErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<List<JadwalKonsultasiModel>>();
            return ApiResult<List<JadwalKonsultasiModel>>.Ok(data ?? new List<JadwalKonsultasiModel>());
        }
        catch
        {
            return ApiResult<List<JadwalKonsultasiModel>>.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult<List<JadwalKonsultasiModel>>> GetTersediaByDosenAsync(int dosenId)
    {
        try
        {
            var response = await _http.GetAsync($"api/dosen/{dosenId}/jadwal-konsultasi/tersedia");
            if (!response.IsSuccessStatusCode)
                return ApiResult<List<JadwalKonsultasiModel>>.Gagal(
                    await ApiHelper.BacaPesanErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<List<JadwalKonsultasiModel>>();
            return ApiResult<List<JadwalKonsultasiModel>>.Ok(data ?? new List<JadwalKonsultasiModel>());
        }
        catch
        {
            return ApiResult<List<JadwalKonsultasiModel>>.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult> TambahAsync(JadwalKonsultasiModel jadwal)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/jadwal-konsultasi", jadwal);
            if (!response.IsSuccessStatusCode)
                return ApiResult.Gagal(await ApiHelper.BacaPesanErrorAsync(response));

            return ApiResult.Ok("Jadwal berhasil ditambahkan.");
        }
        catch
        {
            return ApiResult.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult> UbahAsync(int id, JadwalKonsultasiModel jadwal)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"api/jadwal-konsultasi/{id}", jadwal);
            if (!response.IsSuccessStatusCode)
                return ApiResult.Gagal(await ApiHelper.BacaPesanErrorAsync(response));

            return ApiResult.Ok("Jadwal berhasil diperbarui.");
        }
        catch
        {
            return ApiResult.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult> HapusAsync(int id)
    {
        try
        {
            var response = await _http.DeleteAsync($"api/jadwal-konsultasi/{id}");
            if (!response.IsSuccessStatusCode)
                return ApiResult.Gagal(await ApiHelper.BacaPesanErrorAsync(response));

            return ApiResult.Ok("Jadwal berhasil dihapus.");
        }
        catch
        {
            return ApiResult.Gagal(ApiHelper.PesanApiMati);
        }
    }
}