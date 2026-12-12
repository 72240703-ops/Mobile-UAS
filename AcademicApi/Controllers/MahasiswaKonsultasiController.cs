// ============================================================================
// PENJELASAN FILE: Controllers/MahasiswaKonsultasiController.cs
// [BAGIAN 1: AcademicApi]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   GET /api/mahasiswa/{mahasiswaId}/konsultasi
//   Mengambil semua konsultasi milik satu mahasiswa (riwayat + status),
//   diurutkan yang terbaru dulu. Dipakai halaman "Konsultasi Saya".
// ============================================================================
using AcademicApi.Data;
using AcademicApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicApi.Controllers;

[ApiController]
[Route("api/mahasiswa/{mahasiswaId}/konsultasi")]
public class MahasiswaKonsultasiController : ControllerBase
{
    private readonly AcademicDbContext _db;

    public MahasiswaKonsultasiController(AcademicDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<KonsultasiDto>>> GetByMahasiswa(int mahasiswaId)
    {
        if (!await _db.Mahasiswas.AnyAsync(m => m.MahasiswaId == mahasiswaId))
            return NotFound(new { pesan = $"Mahasiswa dengan ID {mahasiswaId} tidak ditemukan." });

        var data = await _db.Konsultasis
            .AsNoTracking()
            .Where(k => k.MahasiswaId == mahasiswaId)
            .Include(k => k.Jadwal!).ThenInclude(j => j.Dosen)
            .Include(k => k.Mahasiswa)
            .OrderByDescending(k => k.TanggalPengajuan)
            .ToListAsync();

        var hasil = data.Select(k =>
        {
            // Navigasi diambil dari entity yang sudah di-load; proyeksi manual
            // supaya tidak ada referens yang belum ter-load.
            var jadwal = k.Jadwal;
            var dosen = jadwal?.Dosen;
            var mahasiswa = k.Mahasiswa;
            return new KonsultasiDto
            {
                KonsultasiId = k.KonsultasiId,
                JadwalKonsultasiId = k.JadwalKonsultasiId,
                TanggalJadwal = jadwal?.Tanggal ?? default,
                JamMulai = jadwal?.JamMulai ?? default,
                JamSelesai = jadwal?.JamSelesai ?? default,
                Metode = jadwal?.Metode ?? "",
                Lokasi = jadwal?.Lokasi ?? "",
                DosenId = jadwal?.DosenId ?? 0,
                NamaDosen = dosen?.NamaDosen ?? "",
                MahasiswaId = k.MahasiswaId,
                NamaMahasiswa = mahasiswa?.NamaMahasiswa ?? "",
                Nim = mahasiswa?.Nim ?? "",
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
        }).ToList();

        return Ok(hasil);
    }
}