// ============================================================================
// PENJELASAN FILE: Services/LocalStorageService.cs      [BAGIAN 2: HybridApp]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Penyimpanan lokal SQLite (lokal DB di aplikasi) untuk mode offline:
//     - cache jadwal dan konsultasi terakhir
//     - draft konsultasi (Id=1) yang tidak hilang saat aplikasi ditutup
//     - antrean sinkronisasi (Pending/Synced/Failed) beserta retry/error
//     - waktu terakhir sinkronisasi (Preferences)
//
//   Setiap method membuka LokalDbContext baru lewat IDbContextFactory
//   (DbContext tidak aman dipakai bersama lintas halaman). EnsureCreated
//   dipanggil sekali per sesi lewat tugas yang di-cache.
// ============================================================================
using System.Globalization;
using System.Text.Json;
using AcademicHybridApp.Data;
using AcademicHybridApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Maui.Essentials;

namespace AcademicHybridApp.Services;

public class LocalStorageService
{
    private static readonly JsonSerializerOptions JsonWeb =
        new(JsonSerializerDefaults.Web);

    private const string KeyLastSync = "last_sync";

    private readonly IDbContextFactory<LokalDbContext> _factory;
    private Task? _inisialisasi;

    public LocalStorageService(IDbContextFactory<LokalDbContext> factory)
    {
        _factory = factory;
    }

    private Task SiapkanAsync() => _inisialisasi ??= InisialisasiAsync();

    private async Task InisialisasiAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        await db.Database.EnsureCreatedAsync();
    }

    private async Task<LokalDbContext> BuatDbContextAsync()
    {
        await SiapkanAsync();
        return await _factory.CreateDbContextAsync();
    }

    // ===== Cache jadwal =====
    public async Task SimpanJadwalAsync(IEnumerable<JadwalKonsultasiModel> jadwal)
    {
        await using var db = await BuatDbContextAsync();
        db.JadwalCaches.RemoveRange(db.JadwalCaches);

        foreach (var item in jadwal)
            db.JadwalCaches.Add(Map(item));

        await db.SaveChangesAsync();
    }

    public async Task<List<JadwalKonsultasiModel>> AmbilJadwalAsync()
    {
        await using var db = await BuatDbContextAsync();
        var data = await db.JadwalCaches.ToListAsync();
        return data.OrderBy(x => x.Tanggal).ThenBy(x => x.JamMulai).Select(ToModel).ToList();
    }

    // ===== Cache konsultasi =====
    public async Task SimpanKonsultasiAsync(IEnumerable<KonsultasiModel> konsultasi)
    {
        await using var db = await BuatDbContextAsync();
        db.KonsultasiCaches.RemoveRange(db.KonsultasiCaches);

        foreach (var item in konsultasi)
            db.KonsultasiCaches.Add(Map(item));

        await db.SaveChangesAsync();
    }

    public async Task<List<KonsultasiModel>> AmbilKonsultasiAsync()
    {
        await using var db = await BuatDbContextAsync();
        var data = await db.KonsultasiCaches.ToListAsync();
        return data.Select(ToModel)
            .OrderByDescending(k => k.TanggalPengajuan)
            .ToList();
    }

    // Memperbarui satu konsultasi di cache (mis. hasil check-in saat sync).
    public async Task UpsertKonsultasiAsync(KonsultasiModel konsultasi)
    {
        var semua = await AmbilKonsultasiAsync();
        var index = semua.FindIndex(k => k.KonsultasiId == konsultasi.KonsultasiId);
        if (index >= 0)
            semua[index] = konsultasi;
        else
            semua.Add(konsultasi);

        await SimpanKonsultasiAsync(semua);
    }

    // ===== Draft =====
    public async Task SimpanDraftAsync(int jadwalKonsultasiId, string topik, string deskripsi)
    {
        await using var db = await BuatDbContextAsync();
        var draft = await db.DraftKonsultasis.FindAsync(1);
        var draftBaru = draft == null;
        draft ??= new DraftKonsultasi { Id = 1 };

        draft.JadwalKonsultasiId = jadwalKonsultasiId;
        draft.Topik = topik;
        draft.Deskripsi = deskripsi;
        draft.DiperbaruiUtc = DateTime.UtcNow.ToString("O");

        if (draftBaru)
            db.DraftKonsultasis.Add(draft);
        else
            db.DraftKonsultasis.Update(draft);

        await db.SaveChangesAsync();
    }

    public async Task<DraftKonsultasiModel?> AmbilDraftAsync()
    {
        await using var db = await BuatDbContextAsync();
        var draft = await db.DraftKonsultasis.FindAsync(1);
        if (draft == null)
            return null;

        return new DraftKonsultasiModel
        {
            JadwalKonsultasiId = draft.JadwalKonsultasiId,
            Topik = draft.Topik,
            Deskripsi = draft.Deskripsi,
            Diperbarui = DateTime.TryParse(draft.DiperbaruiUtc, CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out var nilai)
                ? nilai
                : DateTime.UtcNow
        };
    }

    public async Task HapusDraftAsync()
    {
        await using var db = await BuatDbContextAsync();
        var draft = await db.DraftKonsultasis.FindAsync(1);
        if (draft != null)
        {
            db.DraftKonsultasis.Remove(draft);
            await db.SaveChangesAsync();
        }
    }

    // ===== Antrean sinkronisasi =====
    public async Task TambahAntreanAsync(string entityType, int entityId, string operation, object payload)
    {
        var payloadJson = JsonSerializer.Serialize(payload, JsonWeb);

        await using var db = await BuatDbContextAsync();
        db.AntreanSinkronisasins.Add(new AntreanSinkronisasi
        {
            EntityType = entityType,
            EntityId = entityId,
            Operation = operation,
            PayloadJson = payloadJson,
            CreatedAt = DateTime.UtcNow,
            SyncStatus = "Pending",
            RetryCount = 0
        });
        await db.SaveChangesAsync();
    }

    public async Task<List<AntreanSinkronisasiModel>> AmbilAntreanAsync()
    {
        await using var db = await BuatDbContextAsync();
        var data = await db.AntreanSinkronisasins.OrderBy(x => x.LocalId).ToListAsync();

        return data.Select(x => new AntreanSinkronisasiModel
        {
            LocalId = x.LocalId,
            EntityType = x.EntityType,
            EntityId = x.EntityId,
            Operation = x.Operation,
            CreatedAt = x.CreatedAt,
            SyncStatus = x.SyncStatus,
            RetryCount = x.RetryCount,
            LastError = x.LastError,
            // Payload dibutuhkan SinkronService untuk mengirim ulang item
            // setelah aplikasi kembali online. Sebelumnya kolom ini tersimpan
            // di SQLite tetapi hilang saat dipetakan ke model antrean.
            PayloadJson = x.PayloadJson
        }).ToList();
    }

    public async Task<bool> AdaAntreanAktifAsync(string operation, int entityId)
    {
        await using var db = await BuatDbContextAsync();
        return await db.AntreanSinkronisasins.AnyAsync(x =>
            x.Operation == operation &&
            x.EntityId == entityId &&
            (x.SyncStatus == "Pending" || x.SyncStatus == "Failed"));
    }

    public async Task UpdateAntreanAsync(int localId, string status, int retry, string? error)
    {
        await using var db = await BuatDbContextAsync();
        var item = await db.AntreanSinkronisasins.FindAsync(localId);
        if (item == null)
            return;

        item.SyncStatus = status;
        item.RetryCount = retry;
        item.LastError = error;
        await db.SaveChangesAsync();
    }

    public async Task HapusAntreanAsync(int localId)
    {
        await using var db = await BuatDbContextAsync();
        var item = await db.AntreanSinkronisasins.FindAsync(localId);
        if (item != null)
        {
            db.AntreanSinkronisasins.Remove(item);
            await db.SaveChangesAsync();
        }
    }

    // ===== Waktu sinkronisasi terakhir (Preferences) =====
    public Task SetLastSyncAsync(DateTime waktu)
    {
        Preferences.Default.Set(KeyLastSync, waktu.ToString("O", CultureInfo.InvariantCulture));
        return Task.CompletedTask;
    }

    public DateTime? AmbilLastSyncAsync()
    {
        var nilai = Preferences.Default.Get(KeyLastSync, "");
        return DateTime.TryParse(nilai, CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind, out var waktu)
            ? waktu
            : null;
    }

    // ===== Mapping =====
    private static JadwalCache Map(JadwalKonsultasiModel j) => new()
    {
        JadwalKonsultasiId = j.JadwalKonsultasiId,
        DosenId = j.DosenId,
        NamaDosen = j.NamaDosen,
        Tanggal = j.Tanggal?.ToString("yyyy-MM-dd") ?? "",
        JamMulai = j.JamMulai?.ToString("HH:mm") ?? "",
        JamSelesai = j.JamSelesai?.ToString("HH:mm") ?? "",
        Metode = j.Metode,
        Lokasi = j.Lokasi,
        Keterangan = j.Keterangan,
        StatusJadwal = j.StatusJadwal,
        SudahDipesan = j.SudahDipesan,
        DiperbaruiUtc = DateTime.UtcNow
    };

    private static JadwalKonsultasiModel ToModel(JadwalCache j) => new()
    {
        JadwalKonsultasiId = j.JadwalKonsultasiId,
        DosenId = j.DosenId,
        NamaDosen = j.NamaDosen,
        Tanggal = DateOnly.TryParse(j.Tanggal, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var tanggal) ? tanggal : null,
        JamMulai = TimeOnly.TryParse(j.JamMulai, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var mulai) ? mulai : null,
        JamSelesai = TimeOnly.TryParse(j.JamSelesai, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var selesai) ? selesai : null,
        Metode = j.Metode,
        Lokasi = j.Lokasi,
        Keterangan = j.Keterangan,
        StatusJadwal = j.StatusJadwal,
        SudahDipesan = j.SudahDipesan
    };

    private static KonsultasiCache Map(KonsultasiModel k) => new()
    {
        KonsultasiId = k.KonsultasiId,
        JadwalKonsultasiId = k.JadwalKonsultasiId,
        TanggalJadwal = k.TanggalJadwal.ToString("yyyy-MM-dd"),
        JamMulai = k.JamMulai.ToString("HH:mm"),
        JamSelesai = k.JamSelesai.ToString("HH:mm"),
        Metode = k.Metode,
        Lokasi = k.Lokasi,
        DosenId = k.DosenId,
        NamaDosen = k.NamaDosen,
        MahasiswaId = k.MahasiswaId,
        NamaMahasiswa = k.NamaMahasiswa,
        Nim = k.Nim,
        Topik = k.Topik,
        Deskripsi = k.Deskripsi,
        TanggalPengajuan = k.TanggalPengajuan.ToString("O"),
        StatusKonsultasi = k.StatusKonsultasi,
        AlasanPenolakan = k.AlasanPenolakan,
        CatatanDosen = k.CatatanDosen,
        WaktuCheckIn = k.WaktuCheckIn?.ToString("O"),
        LatitudeCheckIn = k.LatitudeCheckIn,
        LongitudeCheckIn = k.LongitudeCheckIn,
        AkurasiLokasi = k.AkurasiLokasi
    };

    private static KonsultasiModel ToModel(KonsultasiCache k) => new()
    {
        KonsultasiId = k.KonsultasiId,
        JadwalKonsultasiId = k.JadwalKonsultasiId,
        TanggalJadwal = DateOnly.TryParse(k.TanggalJadwal, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var tanggal) ? tanggal : DateOnly.MinValue,
        JamMulai = TimeOnly.TryParse(k.JamMulai, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var mulai) ? mulai : TimeOnly.MinValue,
        JamSelesai = TimeOnly.TryParse(k.JamSelesai, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var selesai) ? selesai : TimeOnly.MinValue,
        Metode = k.Metode,
        Lokasi = k.Lokasi,
        DosenId = k.DosenId,
        NamaDosen = k.NamaDosen,
        MahasiswaId = k.MahasiswaId,
        NamaMahasiswa = k.NamaMahasiswa,
        Nim = k.Nim,
        Topik = k.Topik,
        Deskripsi = k.Deskripsi,
        TanggalPengajuan = DateTime.TryParse(k.TanggalPengajuan, CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind, out var pengajuan) ? pengajuan : DateTime.MinValue,
        StatusKonsultasi = k.StatusKonsultasi,
        AlasanPenolakan = k.AlasanPenolakan,
        CatatanDosen = k.CatatanDosen,
        WaktuCheckIn = DateTime.TryParse(k.WaktuCheckIn, CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind, out var checkIn) ? checkIn : null,
        LatitudeCheckIn = k.LatitudeCheckIn,
        LongitudeCheckIn = k.LongitudeCheckIn,
        AkurasiLokasi = k.AkurasiLokasi
    };
}
