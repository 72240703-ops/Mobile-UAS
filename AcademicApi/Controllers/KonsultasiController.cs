// ============================================================================
// PENJELASAN FILE: Controllers/KonsultasiController.cs   [BAGIAN 1: AcademicApi]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Endpoint inti konsultasi: /api/konsultasi
//     GET  /{id}                    detail konsultasi
//     POST /                       ajukan konsultasi (mahasiswa)
//     PUT  /{id}                   ubah topik/deskripsi saat status Diajukan
//     PUT  /{id}/setujui           dosen setujui
//     PUT  /{id}/tolak             dosen tolak (wajib alasan)
//     PUT  /{id}/selesaikan        dosen simpan catatan dan selesaikan
//     PUT  /{id}/batalkan         mahasiswa/dosen batalkan
//     POST /{id}/check-in          kirim waktu + koordinat lokasi
//
//   Aturan yang diterapkan di sini:
//     - mahasiswa hanya boleh mengajukan jadwal dosen wali
//     - satu jadwal hanya satu konsultasi (unique index di DbContext)
//     - perpindahan status sesuai PDF 4.3; Selesai/Ditolak/Dibatalkan final
//     - check-in hanya Disetujui + TatapMuka + belum check-in
//     - check-in hanya hari konsultasi dan pada jendela -30 ... +60 menit
//       dari jam mulai; validasi waktu/lokasi dilakukan ulang di backend
// ============================================================================
using AcademicApi.Data;
using AcademicApi.DTOs;
using AcademicApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicApi.Controllers;

[ApiController]
[Route("api/konsultasi")]
public class KonsultasiController : ControllerBase
{
    private readonly AcademicDbContext _db;

    public KonsultasiController(AcademicDbContext db)
    {
        _db = db;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<KonsultasiDto>> GetById(int id)
    {
        var konsultasi = await QueryLengkap().FirstOrDefaultAsync(k => k.KonsultasiId == id);
        if (konsultasi == null)
            return NotFound(new { pesan = $"Konsultasi dengan ID {id} tidak ditemukan." });

        return Ok(ToDto(konsultasi));
    }

    [HttpPost]
    public async Task<ActionResult<KonsultasiDto>> Ajukan(KonsultasiRequest dto)
    {
        var jadwal = await _db.JadwalKonsultasis
            .AsNoTracking()
            .Include(j => j.Dosen)
            .FirstOrDefaultAsync(j => j.JadwalKonsultasiId == dto.JadwalKonsultasiId);

        if (jadwal == null)
            return BadRequest(new { pesan = "Jadwal konsultasi tidak ditemukan." });

        var mahasiswa = await _db.Mahasiswas
            .AsNoTracking()
            .Include(m => m.Dosen)
            .FirstOrDefaultAsync(m => m.MahasiswaId == dto.MahasiswaId);

        if (mahasiswa == null)
            return BadRequest(new { pesan = "Mahasiswa tidak ditemukan." });

        if (jadwal.DosenId != mahasiswa.DosenId)
            return StatusCode(StatusCodes.Status403Forbidden,
                new { pesan = "Mahasiswa hanya boleh memilih jadwal milik dosen walinya." });

        if (jadwal.StatusJadwal != StatusJadwalConst.Tersedia)
            return Conflict(new { pesan = "Jadwal sudah dipilih mahasiswa lain." });

        var hariIni = DateOnly.FromDateTime(DateTime.Now);
        var jamSekarang = TimeOnly.FromDateTime(DateTime.Now);
        if (jadwal.Tanggal < hariIni ||
            (jadwal.Tanggal == hariIni && jadwal.JamMulai <= jamSekarang))
            return Conflict(new { pesan = "Jadwal ini sudah lewat. Silakan pilih jadwal lain." });

        if (await _db.Konsultasis.AnyAsync(k => k.JadwalKonsultasiId == jadwal.JadwalKonsultasiId &&
                    k.StatusKonsultasi != StatusKonsultasiConst.Ditolak &&
                    k.StatusKonsultasi != StatusKonsultasiConst.Dibatalkan))
            return Conflict(new { pesan = "Jadwal ini sudah memiliki konsultasi aktif." });

        var konsultasi = new Konsultasi
        {
            JadwalKonsultasiId = jadwal.JadwalKonsultasiId,
            MahasiswaId = mahasiswa.MahasiswaId,
            Topik = dto.Topik.Trim(),
            Deskripsi = dto.Deskripsi.Trim(),
            TanggalPengajuan = DateTime.Now,
            StatusKonsultasi = StatusKonsultasiConst.Diajukan
        };

        _db.Konsultasis.Add(konsultasi);
        jadwal.StatusJadwal = StatusJadwalConst.Dipesan;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Maksimal satu request yang berhasil memasang jadwal (unique index).
            return Conflict(new { pesan = "Jadwal sudah dipilih mahasiswa lain." });
        }

        var baru = await QueryLengkap().FirstAsync(k => k.KonsultasiId == konsultasi.KonsultasiId);
        return CreatedAtAction(nameof(GetById), new { id = konsultasi.KonsultasiId }, ToDto(baru));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<KonsultasiDto>> Ubah(int id, UbahKonsultasiRequest dto)
    {
        var konsultasi = await QueryLengkap().FirstOrDefaultAsync(k => k.KonsultasiId == id);
        if (konsultasi == null)
            return NotFound(new { pesan = $"Konsultasi dengan ID {id} tidak ditemukan." });

        if (konsultasi.StatusKonsultasi != StatusKonsultasiConst.Diajukan)
            return Conflict(new { pesan = "Topik hanya bisa diubah saat status konsultasi Diajukan." });

        konsultasi.Topik = dto.Topik.Trim();
        konsultasi.Deskripsi = dto.Deskripsi.Trim();

        await _db.SaveChangesAsync();
        return Ok(ToDto(konsultasi));
    }

    [HttpPut("{id:int}/setujui")]
    public async Task<ActionResult<KonsultasiDto>> Setujui(int id, [FromQuery] int? dosenId)
    {
        var konsultasi = await QueryLengkap().FirstOrDefaultAsync(k => k.KonsultasiId == id);
        if (konsultasi == null)
            return NotFound(new { pesan = $"Konsultasi dengan ID {id} tidak ditemukan." });

        if (dosenId.HasValue && konsultasi.Jadwal != null && konsultasi.Jadwal.DosenId != dosenId.Value)
            return StatusCode(StatusCodes.Status403Forbidden,
                new { pesan = "Dosen hanya dapat memproses konsultasi mahasiswa bimbingannya." });

        if (konsultasi.StatusKonsultasi != StatusKonsultasiConst.Diajukan)
            return Conflict(new { pesan = "Hanya permohonan berstatus Diajukan yang dapat disetujui." });

        konsultasi.StatusKonsultasi = StatusKonsultasiConst.Disetujui;
        if (konsultasi.Jadwal != null)
            konsultasi.Jadwal.StatusJadwal = StatusJadwalConst.Dipesan;

        await _db.SaveChangesAsync();
        return Ok(ToDto(konsultasi));
    }

    [HttpPut("{id:int}/tolak")]
    public async Task<ActionResult<KonsultasiDto>> Tolak(int id, TolakRequest dto, [FromQuery] int? dosenId)
    {
        var konsultasi = await QueryLengkap().FirstOrDefaultAsync(k => k.KonsultasiId == id);
        if (konsultasi == null)
            return NotFound(new { pesan = $"Konsultasi dengan ID {id} tidak ditemukan." });

        if (dosenId.HasValue && konsultasi.Jadwal != null && konsultasi.Jadwal.DosenId != dosenId.Value)
            return StatusCode(StatusCodes.Status403Forbidden,
                new { pesan = "Dosen hanya dapat memproses konsultasi mahasiswa bimbingannya." });

        if (konsultasi.StatusKonsultasi != StatusKonsultasiConst.Diajukan)
            return Conflict(new { pesan = "Hanya permohonan berstatus Diajukan yang dapat ditolak." });

        if (string.IsNullOrWhiteSpace(dto.AlasanPenolakan))
            return BadRequest(new { pesan = "Alasan penolakan wajib diisi." });

        konsultasi.StatusKonsultasi = StatusKonsultasiConst.Ditolak;
        konsultasi.AlasanPenolakan = dto.AlasanPenolakan.Trim();

        if (konsultasi.Jadwal != null)
            konsultasi.Jadwal.StatusJadwal = StatusJadwalConst.Tersedia;

        await _db.SaveChangesAsync();
        return Ok(ToDto(konsultasi));
    }

    [HttpPut("{id:int}/selesaikan")]
    public async Task<ActionResult<KonsultasiDto>> Selesaikan(int id, SelesaikanRequest? dto, [FromQuery] int? dosenId)
    {
        var konsultasi = await QueryLengkap().FirstOrDefaultAsync(k => k.KonsultasiId == id);
        if (konsultasi == null)
            return NotFound(new { pesan = $"Konsultasi dengan ID {id} tidak ditemukan." });

        if (dosenId.HasValue && konsultasi.Jadwal != null && konsultasi.Jadwal.DosenId != dosenId.Value)
            return StatusCode(StatusCodes.Status403Forbidden,
                new { pesan = "Dosen hanya dapat memproses konsultasi mahasiswa bimbingannya." });

        if (konsultasi.StatusKonsultasi != StatusKonsultasiConst.Disetujui)
            return Conflict(new { pesan = "Hanya konsultasi berstatus Disetujui yang dapat diselesaikan." });

        if (dto?.CatatanDosen is string catatan && !string.IsNullOrWhiteSpace(catatan))
            konsultasi.CatatanDosen = catatan.Trim();

        konsultasi.StatusKonsultasi = StatusKonsultasiConst.Selesai;

        await _db.SaveChangesAsync();
        return Ok(ToDto(konsultasi));
    }

    [HttpPut("{id:int}/batalkan")]
    public async Task<ActionResult<KonsultasiDto>> Batalkan(int id)
    {
        var konsultasi = await QueryLengkap().FirstOrDefaultAsync(k => k.KonsultasiId == id);
        if (konsultasi == null)
            return NotFound(new { pesan = $"Konsultasi dengan ID {id} tidak ditemukan." });

        if (konsultasi.StatusKonsultasi != StatusKonsultasiConst.Diajukan &&
            konsultasi.StatusKonsultasi != StatusKonsultasiConst.Disetujui)
            return Conflict(new { pesan = "Konsultasi yang sudah selesai atau ditolak tidak dapat dibatalkan." });

        konsultasi.StatusKonsultasi = StatusKonsultasiConst.Dibatalkan;

        if (konsultasi.Jadwal != null)
            konsultasi.Jadwal.StatusJadwal = StatusJadwalConst.Tersedia;

        await _db.SaveChangesAsync();
        return Ok(ToDto(konsultasi));
    }

    [HttpPost("{id:int}/check-in")]
    public async Task<ActionResult<KonsultasiDto>> CheckIn(int id, CheckInRequest dto, [FromQuery] int? mahasiswaId)
    {
        var konsultasi = await QueryLengkap().FirstOrDefaultAsync(k => k.KonsultasiId == id);
        if (konsultasi == null)
            return NotFound(new { pesan = $"Konsultasi dengan ID {id} tidak ditemukan." });

        if (mahasiswaId.HasValue && konsultasi.MahasiswaId != mahasiswaId.Value)
            return StatusCode(StatusCodes.Status403Forbidden,
                new { pesan = "Check-in hanya dapat dilakukan oleh mahasiswa yang berkonsultasi." });

        if (konsultasi.StatusKonsultasi != StatusKonsultasiConst.Disetujui)
            return Conflict(new { pesan = "Check-in hanya dilakukan untuk konsultasi berstatus Disetujui." });

        if (konsultasi.Jadwal == null)
            return Conflict(new { pesan = "Data jadwal konsultasi tidak lengkap." });

        if (!MetodeHelper.IsTatapMuka(konsultasi.Jadwal.Metode))
            return Conflict(new { pesan = "Check-in hanya untuk jadwal tatap muka." });

        if (konsultasi.WaktuCheckIn.HasValue)
            return Conflict(new { pesan = "Konsultasi ini sudah melakukan check-in." });

        if (dto == null)
            return BadRequest(new { pesan = "Data check-in wajib diisi." });

        if (dto.Latitude < -90 || dto.Latitude > 90)
            return BadRequest(new { pesan = "Latitude harus antara -90 dan 90." });

        if (dto.Longitude < -180 || dto.Longitude > 180)
            return BadRequest(new { pesan = "Longitude harus antara -180 dan 180." });

        if (dto.AkurasiLokasi.HasValue && dto.AkurasiLokasi.Value <= 0)
            return BadRequest(new { pesan = "Akurasi lokasi harus lebih dari 0." });

        var waktu = dto.WaktuCheckIn ?? DateTime.Now;
        var mulai = konsultasi.Jadwal.Tanggal.ToDateTime(konsultasi.Jadwal.JamMulai);
        var awal = mulai.AddMinutes(-30);
        // Aturan check-in tetap: 30 menit sebelum sampai 60 menit setelah
        // jam mulai. DateTime penuh dipakai agar jadwal lintas tengah malam
        // tetap dihitung dengan benar.
        var akhir = mulai.AddMinutes(60);

        // Bandingkan DateTime penuh agar rentang yang melewati tengah malam
        // tetap valid. Contoh jadwal 23:10 menerima 22:40 sampai 00:10.
        if (waktu < awal || waktu > akhir)
            return Conflict(new { pesan = $"Check-in hanya bisa antara {Format(awal)} dan {Format(akhir)}." });

        konsultasi.WaktuCheckIn = waktu;
        konsultasi.LatitudeCheckIn = dto.Latitude;
        konsultasi.LongitudeCheckIn = dto.Longitude;
        konsultasi.AkurasiLokasi = dto.AkurasiLokasi;

        await _db.SaveChangesAsync();
        return Ok(ToDto(konsultasi));
    }

    // Query dengan relasi yang dibutuhkan DTO (tanpa navigation property berulang).
    private IQueryable<Konsultasi> QueryLengkap() =>
        _db.Konsultasis
            .Include(k => k.Jadwal!).ThenInclude(j => j.Dosen)
            .Include(k => k.Mahasiswa);

    private static KonsultasiDto ToDto(Konsultasi k) => new()
    {
        KonsultasiId = k.KonsultasiId,
        JadwalKonsultasiId = k.JadwalKonsultasiId,
        TanggalJadwal = k.Jadwal!.Tanggal,
        JamMulai = k.Jadwal.JamMulai,
        JamSelesai = k.Jadwal.JamSelesai,
        Metode = k.Jadwal.Metode,
        Lokasi = k.Jadwal.Lokasi,
        DosenId = k.Jadwal.DosenId,
        NamaDosen = k.Jadwal.Dosen!.NamaDosen,
        MahasiswaId = k.MahasiswaId,
        NamaMahasiswa = k.Mahasiswa!.NamaMahasiswa,
        Nim = k.Mahasiswa.Nim,
        Topik = k.Topik,
        Deskripsi = k.Deskripsi,
        TanggalPengajuan = k.TanggalPengajuan,
        StatusKonsultasi = k.StatusKonsultasi,
        AlasanPenolakan = k.AlasanPenolakan,
        CatatanDosen = k.CatatanDosen,
        WaktuCheckIn = k.WaktuCheckIn,
        LatitudeCheckIn = k.LatitudeCheckIn,
        LongitudeCheckIn = k.LongitudeCheckIn,
        AkurasiLokasi = k.AkurasiLokasi
    };

    private static string Format(DateTime waktu) => waktu.ToString("HH:mm");
}
