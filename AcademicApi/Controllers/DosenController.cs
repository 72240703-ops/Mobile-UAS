// ============================================================================
// PENJELASAN FILE: Controllers/DosenController.cs          [BAGIAN 1: AcademicApi]
// Sumber penjelasan: penjelasanmobile.docx
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Ini adalah "pintu masuk" untuk semua operasi dosen. Kalau aplikasi mobile
//   mau lihat / menambah / mengubah / menghapus dosen, semua lewat file ini.
//
//   using statements .............................. import namespace yang dipakai
//   [ApiController] ............................... penanda API controller
//                                                   (validasi model otomatis)
//   [Route("api/[controller]")] ................... route otomatis -> /api/Dosen
//   class DosenController : ControllerBase ......... class controller-nya
//   private readonly AcademicDbContext _db ......... objek database context
//   Constructor(DosenController) .................. dependency injection DbContext
//   [HttpGet] GetAll([FromQuery] string? cari) ..... GET daftar dosen + pencarian
//   [HttpGet("{id}")] GetById(int id) .............. GET satu dosen
//   [HttpPost] Create(DosenDto dto) ............... POST tambah dosen
//   [HttpPut("{id}")] Update(int id, DosenDto dto) . PUT ubah dosen
//   [HttpDelete("{id}")] Delete(int id) ............ DELETE hapus dosen
//   KeDto(Dosen) ................................... Model -> DTO (hindari duplikasi)
// ============================================================================
using AcademicApi.Data;
using AcademicApi.DTOs;
using AcademicApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DosenController : ControllerBase
{
    private readonly AcademicDbContext _db;

    public DosenController(AcademicDbContext db)
    {
        _db = db;
    }

    // GET /api/dosen  atau  /api/dosen?cari=anita  (pencarian case-insensitive)
    [HttpGet]
    public async Task<ActionResult<List<DosenDto>>> GetAll([FromQuery] string? cari) //cari dosen
    {
        // Mulai dari seluruh data tabel Dosens; query dibangun bertahap (bisa difilter).
        var query = _db.Dosens.AsQueryable();

        if (!string.IsNullOrWhiteSpace(cari))
        {
            // Pola SQL LIKE: %cari% = cocok di mana saja di dalam teks.
            string pola = $"%{cari}%";
            // Filter: nama ATAU NIDN mengandung kata cari (case-insensitive di SQLite).
            query = query.Where(d => EF.Functions.Like(d.NamaDosen, pola) || EF.Functions.Like(d.Nidn, pola));
        }

        // Eksekusi query: urutkan nama, proyeksikan ke DosenDto, baru jalankan ke database.
        var data = await query
            .OrderBy(d => d.NamaDosen)
            .Select(d => new DosenDto
            {
                DosenId = d.DosenId,
                Nidn = d.Nidn,
                NamaDosen = d.NamaDosen,
                Email = d.Email,
                Prodi = d.Prodi
            })
            .ToListAsync();

        return Ok(data);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DosenDto>> GetById(int id)
    {
        var dosen = await _db.Dosens.FindAsync(id);
        if (dosen == null)
            return NotFound(new { pesan = $"Dosen dengan ID {id} tidak ditemukan." });

        return Ok(KeDto(dosen));
    }

    [HttpPost]
    public async Task<ActionResult<DosenDto>> Create(DosenDto dto) //tambah dosen
    {
        bool nidnSudahAda = await _db.Dosens.AnyAsync(d => d.Nidn == dto.Nidn);
        if (nidnSudahAda)
            return Conflict(new { pesan = $"NIDN {dto.Nidn} sudah digunakan dosen lain." });

        var dosen = new Dosen
        {
            Nidn = dto.Nidn,
            NamaDosen = dto.NamaDosen,
            Email = dto.Email,
            Prodi = dto.Prodi
        };

        _db.Dosens.Add(dosen);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = dosen.DosenId }, KeDto(dosen));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, DosenDto dto) //edit dosen
    {
        var dosen = await _db.Dosens.FindAsync(id);
        if (dosen == null)
            return NotFound(new { pesan = $"Dosen dengan ID {id} tidak ditemukan." });

        bool nidnDipakaiLain = await _db.Dosens
            .AnyAsync(d => d.Nidn == dto.Nidn && d.DosenId != id);
        if (nidnDipakaiLain)
            return Conflict(new { pesan = $"NIDN {dto.Nidn} sudah digunakan dosen lain." });

        dosen.Nidn = dto.Nidn;
        dosen.NamaDosen = dto.NamaDosen;
        dosen.Email = dto.Email;
        dosen.Prodi = dto.Prodi;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) //hapus dosen
    {
        var dosen = await _db.Dosens.FindAsync(id);
        if (dosen == null)
            return NotFound(new { pesan = $"Dosen dengan ID {id} tidak ditemukan." });

        bool masihJadiWali = await _db.Mahasiswas.AnyAsync(m => m.DosenId == id);
        if (masihJadiWali)
            return Conflict(new
            {
                pesan = $"Dosen {dosen.NamaDosen} tidak dapat dihapus karena masih menjadi dosen wali mahasiswa."
            });

        bool adaJadwal = await _db.JadwalKonsultasis.AnyAsync(j => j.DosenId == id);
        if (adaJadwal)
            return Conflict(new
            {
                pesan = $"Dosen {dosen.NamaDosen} tidak dapat dihapus karena masih memiliki jadwal konsultasi."
            });

        _db.Dosens.Remove(dosen);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static DosenDto KeDto(Dosen d) => new DosenDto //Method kecil untuk mengubah Dosen (entity/model) menjadi DosenDto, supaya kode tidak berulang. Dipakai di GetById dan Create.
    {
        DosenId = d.DosenId,
        Nidn = d.Nidn,
        NamaDosen = d.NamaDosen,
        Email = d.Email,
        Prodi = d.Prodi
    };
}
