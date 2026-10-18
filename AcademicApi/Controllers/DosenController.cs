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
    public async Task<ActionResult<List<DosenDto>>> GetAll([FromQuery] string? cari)
    {
        var query = _db.Dosens.AsQueryable();

        if (!string.IsNullOrWhiteSpace(cari))
        {
            string pola = $"%{cari}%";
            query = query.Where(d => EF.Functions.Like(d.NamaDosen, pola) || EF.Functions.Like(d.Nidn, pola));
        }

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
    public async Task<ActionResult<DosenDto>> Create(DosenDto dto)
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
    public async Task<IActionResult> Update(int id, DosenDto dto)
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
    public async Task<IActionResult> Delete(int id)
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

        _db.Dosens.Remove(dosen);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static DosenDto KeDto(Dosen d) => new DosenDto
    {
        DosenId = d.DosenId,
        Nidn = d.Nidn,
        NamaDosen = d.NamaDosen,
        Email = d.Email,
        Prodi = d.Prodi
    };
}
