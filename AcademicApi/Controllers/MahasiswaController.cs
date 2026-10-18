using AcademicApi.Data;
using AcademicApi.DTOs;
using AcademicApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicControllers;

[ApiController]
[Route("api/[controller]")]
public class MahasiswaController : ControllerBase
{
    private readonly AcademicDbContext _db;

    public MahasiswaController(AcademicDbContext db)
    {
        _db = db;
    }

    // GET /api/mahasiswa
    //   ?cari=budi      -> cari NIM / nama mahasiswa (case-insensitive)
    //   ?dosenId=3      -> filter berdasarkan dosen wali
    //   ?angkatan=2024  -> filter berdasarkan angkatan
    [HttpGet]
    public async Task<ActionResult<List<MahasiswaDto>>> GetAll(
        [FromQuery] string? cari,
        [FromQuery] int? dosenId,
        [FromQuery] int? angkatan)
    {
        var query = _db.Mahasiswas.AsQueryable();

        if (!string.IsNullOrWhiteSpace(cari))
        {
            string pola = $"%{cari}%";
            query = query.Where(m => EF.Functions.Like(m.NamaMahasiswa, pola) || EF.Functions.Like(m.Nim, pola));
        }

        if (dosenId.HasValue && dosenId.Value > 0)
            query = query.Where(m => m.DosenId == dosenId.Value);

        if (angkatan.HasValue && angkatan.Value > 0)
            query = query.Where(m => m.Angkatan == angkatan.Value);

        var data = await ProyeksiKeDto(query.OrderBy(m => m.Nim)).ToListAsync();
        return Ok(data);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MahasiswaDto>> GetById(int id)
    {
        var data = await ProyeksiKeDto(_db.Mahasiswas.Where(m => m.MahasiswaId == id))
            .FirstOrDefaultAsync();

        if (data == null)
            return NotFound(new { pesan = $"Mahasiswa dengan ID {id} tidak ditemukan." });

        return Ok(data);
    }

    [HttpPost]
    public async Task<ActionResult<MahasiswaDto>> Create(MahasiswaDto dto)
    {
        bool dosenAda = await _db.Dosens.AnyAsync(d => d.DosenId == dto.DosenId);
        if (!dosenAda)
            return BadRequest(new { pesan = "Dosen wali yang dipilih tidak ditemukan." });

        bool nimSudahAda = await _db.Mahasiswas.AnyAsync(m => m.Nim == dto.Nim);
        if (nimSudahAda)
            return Conflict(new { pesan = $"NIM {dto.Nim} sudah digunakan mahasiswa lain." });

        var mahasiswa = new Mahasiswa
        {
            Nim = dto.Nim,
            NamaMahasiswa = dto.NamaMahasiswa,
            Email = dto.Email,
            Angkatan = dto.Angkatan,
            DosenId = dto.DosenId
        };

        _db.Mahasiswas.Add(mahasiswa);
        await _db.SaveChangesAsync();

        var hasil = await ProyeksiKeDto(
                _db.Mahasiswas.Where(m => m.MahasiswaId == mahasiswa.MahasiswaId))
            .FirstAsync();

        return CreatedAtAction(nameof(GetById), new { id = mahasiswa.MahasiswaId }, hasil);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, MahasiswaDto dto)
    {
        var mahasiswa = await _db.Mahasiswas.FindAsync(id);
        if (mahasiswa == null)
            return NotFound(new { pesan = $"Mahasiswa dengan ID {id} tidak ditemukan." });

        bool dosenAda = await _db.Dosens.AnyAsync(d => d.DosenId == dto.DosenId);
        if (!dosenAda)
            return BadRequest(new { pesan = "Dosen wali yang dipilih tidak ditemukan." });

        bool nimDipakaiLain = await _db.Mahasiswas
            .AnyAsync(m => m.Nim == dto.Nim && m.MahasiswaId != id);
        if (nimDipakaiLain)
            return Conflict(new { pesan = $"NIM {dto.Nim} sudah digunakan mahasiswa lain." });

        mahasiswa.Nim = dto.Nim;
        mahasiswa.NamaMahasiswa = dto.NamaMahasiswa;
        mahasiswa.Email = dto.Email;
        mahasiswa.Angkatan = dto.Angkatan;
        mahasiswa.DosenId = dto.DosenId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var mahasiswa = await _db.Mahasiswas.FindAsync(id);
        if (mahasiswa == null)
            return NotFound(new { pesan = $"Mahasiswa dengan ID {id} tidak ditemukan." });

        _db.Mahasiswas.Remove(mahasiswa);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static IQueryable<MahasiswaDto> ProyeksiKeDto(IQueryable<Mahasiswa> query)
    {
        return query.Select(m => new MahasiswaDto
        {
            MahasiswaId = m.MahasiswaId,
            Nim = m.Nim,
            NamaMahasiswa = m.NamaMahasiswa,
            Email = m.Email,
            Angkatan = m.Angkatan,
            DosenId = m.DosenId,
            NamaDosenWali = m.Dosen!.NamaDosen
        });
    }
}
