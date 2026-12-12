// ============================================================================
// PENJELASAN FILE: Services/SinkronService.cs            [BAGIAN 2: HybridApp]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Mengirim antrean lokal saat online (PDF 8.3-8.4):
//     - AjukanKonsultasi: POST /api/konsultasi; hasil disimpan ke cache konsultasi.
//     - CheckIn: POST /api/konsultasi/{id}/check-in; hasil diperbarui di cache.
//   Status: Pending -> Synced (berhasil) atau Failed (pesan error disimpan).
//   Jaringan gagal/ API mati: data dibiarkan Pending dan hasil.ApiMati = true,
//   sehingga pengguna dapat menekan "Sinkronkan" lagi saat koneksi kembali.
// ============================================================================
using System.Net.Http.Json;
using System.Text.Json;
using AcademicHybridApp.Models;

namespace AcademicHybridApp.Services;

public class SinkronHasil
{
    public int Berhasil { get; set; }
    public int Gagal { get; set; }
    public int Total { get; set; }
    public bool ApiMati { get; set; }
}

public class SinkronService
{
    private static readonly JsonSerializerOptions JsonWeb =
        new(JsonSerializerDefaults.Web);

    private readonly LocalStorageService _lokal;
    private readonly HttpClient _http;

    public SinkronService(LocalStorageService lokal, HttpClient http)
    {
        _lokal = lokal;
        _http = http;
    }

    public async Task<SinkronHasil> SinkronkanAsync()
    {
        var antrean = await _lokal.AmbilAntreanAsync();
        var hasil = new SinkronHasil { Total = antrean.Count };

        if (antrean.Count == 0)
            return hasil;

        foreach (var item in antrean
                     .Where(x => x.SyncStatus == "Pending" || x.SyncStatus == "Failed")
                     .ToList())
        {
            try
            {
                if (item.Operation == "AjukanKonsultasi")
                {
                    var payload = JsonSerializer.Deserialize<KonsultasiRequestModel>(item.PayloadJson ?? "", JsonWeb);
                    if (payload == null)
                    {
                        await _lokal.UpdateAntreanAsync(item.LocalId, "Failed", item.RetryCount + 1,
                            "Payload pengajuan tidak valid.");
                        hasil.Gagal++;
                        continue;
                    }

                    var response = await _http.PostAsJsonAsync("api/konsultasi", payload);
                    if (response.IsSuccessStatusCode)
                    {
                        var created = await response.Content.ReadFromJsonAsync<KonsultasiModel>(JsonWeb);
                        if (created != null)
                            await _lokal.UpsertKonsultasiAsync(created);

                        await _lokal.UpdateAntreanAsync(item.LocalId, "Synced", 0, null);
                        hasil.Berhasil++;
                    }
                    else
                    {
                        var pesan = await ApiHelper.BacaPesanErrorAsync(response);
                        await _lokal.UpdateAntreanAsync(item.LocalId, "Failed", item.RetryCount + 1, pesan);
                        hasil.Gagal++;
                    }
                }
                else if (item.Operation == "CheckIn")
                {
                    var payload = JsonSerializer.Deserialize<CheckInModel>(item.PayloadJson ?? "", JsonWeb);
                    if (payload == null)
                    {
                        await _lokal.UpdateAntreanAsync(item.LocalId, "Failed", item.RetryCount + 1,
                            "Payload check-in tidak valid.");
                        hasil.Gagal++;
                        continue;
                    }

                    var endpoint = payload.MahasiswaId.HasValue
                        ? $"api/konsultasi/{item.EntityId}/check-in?mahasiswaId={payload.MahasiswaId.Value}"
                        : $"api/konsultasi/{item.EntityId}/check-in";
                    var response = await _http.PostAsJsonAsync(endpoint, payload);
                    if (response.IsSuccessStatusCode)
                    {
                        var updated = await response.Content.ReadFromJsonAsync<KonsultasiModel>(JsonWeb);
                        if (updated != null)
                            await _lokal.UpsertKonsultasiAsync(updated);

                        await _lokal.UpdateAntreanAsync(item.LocalId, "Synced", 0, null);
                        hasil.Berhasil++;
                    }
                    else
                    {
                        var pesan = await ApiHelper.BacaPesanErrorAsync(response);
                        await _lokal.UpdateAntreanAsync(item.LocalId, "Failed", item.RetryCount + 1, pesan);
                        hasil.Gagal++;
                    }
                }
                else
                {
                    await _lokal.UpdateAntreanAsync(item.LocalId, "Failed", item.RetryCount + 1,
                        "Operasi tidak dikenali.");
                    hasil.Gagal++;
                }
            }
            catch
            {
                // API mati / tidak ada jaringan: hentikan pengiriman dan kembalikan
                // status ke Pending agar retry berikutnya tetap jelas bagi pengguna.
                await _lokal.UpdateAntreanAsync(item.LocalId, "Pending", item.RetryCount, null);
                hasil.ApiMati = true;
                break;
            }
        }

        if (hasil.Berhasil > 0)
            await _lokal.SetLastSyncAsync(DateTime.Now);

        return hasil;
    }
}
