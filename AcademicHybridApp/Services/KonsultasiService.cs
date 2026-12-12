// ============================================================================
// PENJELASAN FILE: Services/KonsultasiService.cs         [BAGIAN 2: HybridApp]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Pembungkus HttpClient untuk endpoint konsultasi:
//     GET  api/konsultasi/{id}
//     GET  api/mahasiswa/{mahasiswaId}/konsultasi
//     GET  api/dosen/{dosenId}/konsultasi
//     POST api/konsultasi
//     PUT  api/konsultasi/{id}/setujui?dosenId=
//     PUT  api/konsultasi/{id}/tolak?dosenId=   (body: alasanPenolakan)
//     PUT  api/konsultasi/{id}/selesaikan?dosenId= (body: catatanDosen)
//     PUT  api/konsultasi/{id}/batalkan
//     POST api/konsultasi/{id}/check-in?mahasiswaId=
// ============================================================================
using System.Net.Http.Json;
using AcademicHybridApp.Models;

namespace AcademicHybridApp.Services;

public class KonsultasiService
{
    private readonly HttpClient _http;

    public KonsultasiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ApiResult<KonsultasiModel>> GetByIdAsync(int id)
    {
        try
        {
            var response = await _http.GetAsync($"api/konsultasi/{id}");
            if (!response.IsSuccessStatusCode)
                return ApiResult<KonsultasiModel>.Gagal(await ApiHelper.BacaPesanErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<KonsultasiModel>();
            return ApiResult<KonsultasiModel>.Ok(data!);
        }
        catch
        {
            return ApiResult<KonsultasiModel>.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult<List<KonsultasiModel>>> GetByMahasiswaAsync(int mahasiswaId)
    {
        try
        {
            var response = await _http.GetAsync($"api/mahasiswa/{mahasiswaId}/konsultasi");
            if (!response.IsSuccessStatusCode)
                return ApiResult<List<KonsultasiModel>>.Gagal(
                    await ApiHelper.BacaPesanErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<List<KonsultasiModel>>();
            return ApiResult<List<KonsultasiModel>>.Ok(data ?? new List<KonsultasiModel>());
        }
        catch
        {
            return ApiResult<List<KonsultasiModel>>.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult<List<KonsultasiModel>>> GetByDosenAsync(int dosenId)
    {
        try
        {
            var response = await _http.GetAsync($"api/dosen/{dosenId}/konsultasi");
            if (!response.IsSuccessStatusCode)
                return ApiResult<List<KonsultasiModel>>.Gagal(
                    await ApiHelper.BacaPesanErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<List<KonsultasiModel>>();
            return ApiResult<List<KonsultasiModel>>.Ok(data ?? new List<KonsultasiModel>());
        }
        catch
        {
            return ApiResult<List<KonsultasiModel>>.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult<KonsultasiModel>> AjukanAsync(KonsultasiRequestModel request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/konsultasi", request);
            if (!response.IsSuccessStatusCode)
                return ApiResult<KonsultasiModel>.Gagal(
                    await ApiHelper.BacaPesanErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<KonsultasiModel>();
            return ApiResult<KonsultasiModel>.Ok(data!);
        }
        catch
        {
            return ApiResult<KonsultasiModel>.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult<KonsultasiModel>> UbahTopikAsync(int id, KonsultasiRequestModel request)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"api/konsultasi/{id}", request);
            if (!response.IsSuccessStatusCode)
                return ApiResult<KonsultasiModel>.Gagal(
                    await ApiHelper.BacaPesanErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<KonsultasiModel>();
            return ApiResult<KonsultasiModel>.Ok(data!);
        }
        catch
        {
            return ApiResult<KonsultasiModel>.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult<KonsultasiModel>> SetujuiAsync(int id, int dosenId)
    {
        try
        {
            var response = await _http.PutAsync($"api/konsultasi/{id}/setujui?dosenId={dosenId}", null);
            if (!response.IsSuccessStatusCode)
                return ApiResult<KonsultasiModel>.Gagal(
                    await ApiHelper.BacaPesanErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<KonsultasiModel>();
            return ApiResult<KonsultasiModel>.Ok(data!);
        }
        catch
        {
            return ApiResult<KonsultasiModel>.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult<KonsultasiModel>> TolakAsync(int id, string alasan, int dosenId)
    {
        try
        {
            var response = await _http.PutAsJsonAsync(
                $"api/konsultasi/{id}/tolak?dosenId={dosenId}",
                new { alasanPenolakan = alasan });
            if (!response.IsSuccessStatusCode)
                return ApiResult<KonsultasiModel>.Gagal(
                    await ApiHelper.BacaPesanErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<KonsultasiModel>();
            return ApiResult<KonsultasiModel>.Ok(data!);
        }
        catch
        {
            return ApiResult<KonsultasiModel>.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult<KonsultasiModel>> SelesaikanAsync(int id, string? catatan, int dosenId)
    {
        try
        {
            var response = await _http.PutAsJsonAsync(
                $"api/konsultasi/{id}/selesaikan?dosenId={dosenId}",
                new { catatanDosen = catatan });
            if (!response.IsSuccessStatusCode)
                return ApiResult<KonsultasiModel>.Gagal(
                    await ApiHelper.BacaPesanErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<KonsultasiModel>();
            return ApiResult<KonsultasiModel>.Ok(data!);
        }
        catch
        {
            return ApiResult<KonsultasiModel>.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult<KonsultasiModel>> BatalkanAsync(int id)
    {
        try
        {
            var response = await _http.PutAsync($"api/konsultasi/{id}/batalkan", null);
            if (!response.IsSuccessStatusCode)
                return ApiResult<KonsultasiModel>.Gagal(
                    await ApiHelper.BacaPesanErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<KonsultasiModel>();
            return ApiResult<KonsultasiModel>.Ok(data!);
        }
        catch
        {
            return ApiResult<KonsultasiModel>.Gagal(ApiHelper.PesanApiMati);
        }
    }

    public async Task<ApiResult<KonsultasiModel>> CheckInAsync(int id, CheckInModel data, int mahasiswaId)
    {
        try
        {
            var response = await _http.PostAsJsonAsync(
                $"api/konsultasi/{id}/check-in?mahasiswaId={mahasiswaId}", data);
            if (!response.IsSuccessStatusCode)
                return ApiResult<KonsultasiModel>.Gagal(
                    await ApiHelper.BacaPesanErrorAsync(response));

            var hasil = await response.Content.ReadFromJsonAsync<KonsultasiModel>();
            return ApiResult<KonsultasiModel>.Ok(hasil!);
        }
        catch
        {
            return ApiResult<KonsultasiModel>.Gagal(ApiHelper.PesanApiMati);
        }
    }
}