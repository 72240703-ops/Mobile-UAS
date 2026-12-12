// ============================================================================
// PENJELASAN FILE: Controllers/JadwalKonsultasiController.cs
// [BAGIAN 1: AcademicApi]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   CRUD jadwal konsultasi: /api/jadwal-konsultasi
//     GET  /                       semua jadwal
//     GET  /{id}                   satu jadwal
//     POST /                       tambah jadwal (dosen)
//     PUT  /{id}                   ubah jadwal yang belum dipilih (Tersedia)
//     DELETE /{id}                 hapus jadwal yang belum dipakai
//
//   Aturan:
//     - tanggal tidak boleh lampau; bila hari ini, jam mulai tidak boleh lewat
//     - jam selesai boleh lebih kecil dari jam mulai untuk jadwal lintas tengah
//       malam; jam yang sama tetap tidak boleh karena durasinya nol
//     - metode hanya "TatapMuka" atau "Online"
//     - jadwal yang sudah Dipesan/Dibatalkan tidak bisa diubah/hapus
//     - jadwal yang sudah punya konsultasi tidak bisa dihapus (409)
// ============================================================================
using AcademicApi.Data;
using AcademicApi.DTOs;
using AcademicApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicApi.Controllers;

[ApiController]
[Route("api/jadwal-konsultasi")]
public class JadwalKonsultasiController : ControllerBase
{
    private readonly AcademicDbContext _db;

    public JadwalKonsultasiController(AcademicDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<JadwalKonsultasiDto>>> GetAll()
    {
        var data = await _db.JadwalKonsultasis
            .AsNoTracking()
            .OrderBy(j => j.Tanggal)
            .ThenBy(j => j.JamMulai)
            .Select(j => new JadwalKonsultasiDto
            {
                JadwalKonsultasiId = j.JadwalKonsultasiId,
                DosenId = j.DosenId,
                NamaDosen = j.Dosen!.NamaDosen,
                Tanggal = j.Tanggal,
                JamMulai = j.JamMulai,
                JamSelesai = j.JamSelesai,
                Metode = j.Metode,
                Lokasi = j.Lokasi,
                Keterangan = j.Keterangan,
                StatusJadwal = j.StatusJadwal,
                SudahDipesan = j.StatusJadwal == StatusJadwalConst.Dipesan
            })
            .ToListAsync();

        return Ok(data);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<JadwalKonsultasiDto>> GetById(int id)
    {
        var jadwal = await _db.JadwalKonsultasis
            .AsNoTracking()
            .Include(j => j.Dosen)
            .FirstOrDefaultAsync(j => j.JadwalKonsultasiId == id);

        if (jadwal == null)
            return NotFound(new { pesan = $"Jadwal konsultasi dengan ID {id} tidak ditemukan." });

        return Ok(ToDto(jadwal));
    }

    [HttpPost]
    public async Task<ActionResult<JadwalKonsultasiDto>> Create(JadwalKonsultasiRequest dto)
    {
        if (!await _db.Dosens.AnyAsync(d => d.DosenId == dto.DosenId))
            return BadRequest(new { pesan = "Dosen tidak ditemukan." });

        var validasiInput = ValidasiInput(dto);
        if (validasiInput != null)
            return BadRequest(new { pesan = validasiInput });

        var (valid, pesan) = ValidasiWaktu(dto.Tanggal!.Value, dto.JamMulai!.Value, dto.JamSelesai!.Value);
        if (!valid)
            return BadRequest(new { pesan = pesan });

        var jadwal = new JadwalKonsultasi
        {
            DosenId = dto.DosenId,
            Tanggal = dto.Tanggal.Value,
            JamMulai = dto.JamMulai.Value,
            JamSelesai = dto.JamSelesai.Value,
            Metode = dto.Metode,
            Lokasi = dto.Lokasi.Trim(),
            Keterangan = string.IsNullOrWhiteSpace(dto.Keterangan) ? null : dto.Keterangan.Trim(),
            StatusJadwal = StatusJadwalConst.Tersedia
        };

        _db.JadwalKonsultasis.Add(jadwal);
        await _db.SaveChangesAsync();

        var baru = await _db.JadwalKonsultasis
            .AsNoTracking()
            .Include(j => j.Dosen)
            .FirstAsync(j => j.JadwalKonsultasiId == jadwal.JadwalKonsultasiId);

        return CreatedAtAction(nameof(GetById), new { id = jadwal.JadwalKonsultasiId }, ToDto(baru));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, JadwalKonsultasiRequest dto)
    {
        var jadwal = await _db.JadwalKonsultasis.FindAsync(id);
        if (jadwal == null)
            return NotFound(new { pesan = $"Jadwal konsultasi dengan ID {id} tidak ditemukan." });

        if (jadwal.StatusJadwal != StatusJadwalConst.Tersedia)
            return Conflict(new { pesan = "Jadwal yang sudah dipilih atau dibatalkan tidak dapat diubah." });

        if (!await _db.Dosens.AnyAsync(d => d.DosenId == dto.DosenId))
            return BadRequest(new { pesan = "Dosen tidak ditemukan." });

        var validasiInput = ValidasiInput(dto);
        if (validasiInput != null)
            return BadRequest(new { pesan = validasiInput });

        var (valid, pesan) = ValidasiWaktu(dto.Tanggal!.Value, dto.JamMulai!.Value, dto.JamSelesai!.Value);
        if (!valid)
            return BadRequest(new { pesan = pesan });

        jadwal.DosenId = dto.DosenId;
        jadwal.Tanggal = dto.Tanggal.Value;
        jadwal.JamMulai = dto.JamMulai.Value;
        jadwal.JamSelesai = dto.JamSelesai.Value;
        jadwal.Metode = dto.Metode;
        jadwal.Lokasi = dto.Lokasi.Trim();
        jadwal.Keterangan = string.IsNullOrWhiteSpace(dto.Keterangan) ? null : dto.Keterangan.Trim();

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var jadwal = await _db.JadwalKonsultasis.FindAsync(id);
        if (jadwal == null)
            return NotFound(new { pesan = $"Jadwal konsultasi dengan ID {id} tidak ditemukan." });

        var dipakai = await _db.Konsultasis.AnyAsync(k => k.JadwalKonsultasiId == id);
        if (dipakai || jadwal.StatusJadwal != StatusJadwalConst.Tersedia)
            return Conflict(new { pesan = "Jadwal yang sudah dipilih mahasiswa atau dibatalkan tidak dapat dihapus." });

        _db.JadwalKonsultasis.Remove(jadwal);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // Validasi waktu jadwal: tidak lampau, dan jam selesai tidak boleh sama
    // dengan jam mulai. Jam selesai yang lebih kecil berarti jadwal berlanjut
    // melewati tengah malam, misalnya 23:10 - 00:30.
    // Nilai kembalian: (valid, pesanError).
    private static (bool Valid, string? Pesan) ValidasiWaktu(DateOnly tanggal, TimeOnly jamMulai, TimeOnly jamSelesai)
    {
        var hariIni = DateOnly.FromDateTime(DateTime.Now);

        if (tanggal < hariIni)
            return (false, "Tanggal jadwal tidak boleh lampau.");

        if (tanggal == hariIni && jamMulai <= TimeOnly.FromDateTime(DateTime.Now))
            return (false, "Jam mulai jadwal tidak boleh sudah lewat.");

        if (jamSelesai == jamMulai)
            return (false, "Jam selesai tidak boleh sama dengan jam mulai.");

        return (true, null);
    }

    private static string? ValidasiInput(JadwalKonsultasiRequest dto)
    {
        if (!MetodeHelper.Valid(dto.Metode))
            return "Metode harus Tatap Muka atau Online.";

        if (string.IsNullOrWhiteSpace(dto.Lokasi))
            return "Ruangan atau tautan wajib diisi.";

        return null;
    }

    private static JadwalKonsultasiDto ToDto(JadwalKonsultasi j) => new()
    {
        JadwalKonsultasiId = j.JadwalKonsultasiId,
        DosenId = j.DosenId,
        NamaDosen = j.Dosen!.NamaDosen,
        Tanggal = j.Tanggal,
        JamMulai = j.JamMulai,
        JamSelesai = j.JamSelesai,
        Metode = j.Metode,
        Lokasi = j.Lokasi,
        Keterangan = j.Keterangan,
        StatusJadwal = j.StatusJadwal,
        SudahDipesan = j.StatusJadwal == StatusJadwalConst.Dipesan
    };
}
