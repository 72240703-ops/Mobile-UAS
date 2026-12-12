// ============================================================================
// PENJELASAN FILE: Controllers/DosenKonsultasiController.cs
// [BAGIAN 1: AcademicApi]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   GET /api/dosen/{dosenId}/konsultasi
//   Mengambil semua konsultasi mahasiswa yang dosen wali dosen tersebut,
//   diurutkan yang terbaru dulu. Dipakai halaman "Permohonan Konsultasi".
// ============================================================================
using AcademicApi.Data;
using AcademicApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicApi.Controllers;

[ApiController]
[Route("api/dosen/{dosenId}/konsultasi")]
public class DosenKonsultasiController : ControllerBase
{
    private readonly AcademicDbContext _db;

    public DosenKonsultasiController(AcademicDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<KonsultasiDto>>> GetByDosen(int dosenId)
    {
        if (!await _db.Dosens.AnyAsync(d => d.DosenId == dosenId))
            return NotFound(new { pesan = $"Dosen dengan ID {dosenId} tidak ditemukan." });

        var data = await _db.Konsultasis
            .AsNoTracking()
            .Where(k => k.Mahasiswa != null && k.Mahasiswa.DosenId == dosenId)
            .Include(k => k.Jadwal!).ThenInclude(j => j.Dosen)
            .Include(k => k.Mahasiswa)
            .OrderByDescending(k => k.TanggalPengajuan)
            .ToListAsync();

        var hasil = data.Select(k => new KonsultasiDto
        {
            KonsultasiId = k.KonsultasiId,
            JadwalKonsultasiId = k.JadwalKonsultasiId,
            TanggalJadwal = k.Jadwal?.Tanggal ?? default,
            JamMulai = k.Jadwal?.JamMulai ?? default,
            JamSelesai = k.Jadwal?.JamSelesai ?? default,
            Metode = k.Jadwal?.Metode ?? "",
            Lokasi = k.Jadwal?.Lokasi ?? "",
            DosenId = k.Jadwal?.DosenId ?? dosenId,
            NamaDosen = k.Jadwal?.Dosen?.NamaDosen ?? "",
            MahasiswaId = k.MahasiswaId,
            NamaMahasiswa = k.Mahasiswa?.NamaMahasiswa ?? "",
            Nim = k.Mahasiswa?.Nim ?? "",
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
        }).ToList();

        return Ok(hasil);
    }
}