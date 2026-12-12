// ============================================================================
// PENJELASAN FILE: Controllers/DosenJadwalController.cs
// [BAGIAN 1: AcademicApi]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Jadwal milik satu dosen:
//     GET /api/dosen/{dosenId}/jadwal-konsultasi          semua jadwal dosen
//     GET /api/dosen/{dosenId}/jadwal-konsultasi/tersedia  jadwal yang masih
//                                                         bisa dipilih mahasiswa
//
//   Dosen tidak boleh melihat jadwal milik dosen lain; endpoint ini memakai
//   dosenId dari URL, jadi frontend wajib mengirim ID dosen yang sedang aktif.
// ============================================================================
using AcademicApi.Data;
using AcademicApi.DTOs;
using AcademicApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicApi.Controllers;

[ApiController]
[Route("api/dosen/{dosenId}/jadwal-konsultasi")]
public class DosenJadwalController : ControllerBase
{
    private readonly AcademicDbContext _db;

    public DosenJadwalController(AcademicDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<JadwalKonsultasiDto>>> GetByDosen(int dosenId)
    {
        if (!await _db.Dosens.AnyAsync(d => d.DosenId == dosenId))
            return NotFound(new { pesan = $"Dosen dengan ID {dosenId} tidak ditemukan." });

        var data = await _db.JadwalKonsultasis
            .AsNoTracking()
            .Where(j => j.DosenId == dosenId)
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

    [HttpGet("tersedia")]
    public async Task<ActionResult<List<JadwalKonsultasiDto>>> GetTersedia(int dosenId)
    {
        if (!await _db.Dosens.AnyAsync(d => d.DosenId == dosenId))
            return NotFound(new { pesan = $"Dosen dengan ID {dosenId} tidak ditemukan." });

        var hariIni = DateOnly.FromDateTime(DateTime.Now);
        var jamSekarang = TimeOnly.FromDateTime(DateTime.Now);

        var data = await _db.JadwalKonsultasis
            .AsNoTracking()
            .Where(j => j.DosenId == dosenId &&
                        j.StatusJadwal == StatusJadwalConst.Tersedia &&
                        (j.Tanggal > hariIni || (j.Tanggal == hariIni && j.JamMulai > jamSekarang)))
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
                SudahDipesan = false
            })
            .ToListAsync();

        return Ok(data);
    }
}
