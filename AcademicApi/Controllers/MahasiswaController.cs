// ============================================================================
// PENJELASAN FILE: Controllers/MahasiswaController.cs     [BAGIAN 1: AcademicApi]
// Sumber penjelasan: penjelasanmobile.docx
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Sama seperti DosenController, tapi untuk data mahasiswa. Ada 3 filter
//   pencarian sekaligus dan hasilnya selalu menyertakan NamaDosenWali.
//
//   using statements .............................. import namespace yang dipakai
//   [ApiController] ............................... penanda API controller
//   [Route("api/[controller]")] ................... URL: /api/mahasiswa
//   Constructor(AcademicDbContext db) ............. dependency injection DbContext
//   GetAll(cari, dosenId, angkatan) ............... MENGAMBIL DATA MAHASISWA
//     -> 3 filter sekaligus: cari (nama/NIM), dosenId (dosen wali),
//        angkatan (tahun masuk). Semua opsional: bisa 1, 2, 3, atau nol filter.
//     -> contoh URL: /api/mahasiswa?cari=budi&angkatan=2024
//     -> hasil include NamaDosenWali (nama dosen pembimbing)
//   GetById(id) .................................... ambil satu mahasiswa
//   Create(dto) .................................... TAMBAH MAHASISWA BARU
//     -> validasi 1: dosen wali yang dipilih harus ada di database
//     -> validasi 2: NIM tidak boleh sama dengan mahasiswa lain
//     -> kalau lolos: simpan + return data lengkap dengan NamaDosenWali
//   Update(id, dto) ................................ UBAH DATA MAHASISWA
//     -> validasi sama seperti Create
//   Delete(id) ..................................... HAPUS MAHASISWA
//     -> langsung hapus, tidak perlu cek relasi
//        (mahasiswa tidak "dimiliki" tabel lain)
//   ProyeksiKeDto(IQueryable<Mahasiswa>) ........... method untuk join data
//     -> mengambil data mahasiswa + data dosennya sekaligus
//     -> NamaDosenWali = m.Dosen!.NamaDosen artinya:
//        "ambil nama dosen dari data dosen yang terhubung dengan mahasiswa ini"
// ============================================================================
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
        // Tiga filter di bawah saling independen dan semuanya opsional.
        // Urutan URL contoh: /api/mahasiswa?cari=budi&dosenId=3&angkatan=2024
        var query = _db.Mahasiswas.AsQueryable();

        // Filter 1: cari nama atau NIM (LIKE %cari%).
        if (!string.IsNullOrWhiteSpace(cari))
        {
            string pola = $"%{cari}%";
            query = query.Where(m => EF.Functions.Like(m.NamaMahasiswa, pola) || EF.Functions.Like(m.Nim, pola));
        }

        // Filter 2: hanya mahasiswa yang diampu dosen wali tertentu.
        if (dosenId.HasValue && dosenId.Value > 0)
            query = query.Where(m => m.DosenId == dosenId.Value);

        // Filter 3: hanya mahasiswa dari angkatan tertentu.
        if (angkatan.HasValue && angkatan.Value > 0)
            query = query.Where(m => m.Angkatan == angkatan.Value);

        // Urutkan berdasarkan NIM, lalu gabungkan dengan data dosen (join) lewat ProyeksiKeDto.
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

    // TAMBAH MAHASISWA BARU
    [HttpPost]
    public async Task<ActionResult<MahasiswaDto>> Create(MahasiswaDto dto)
    {
        // Validasi 1: dosen wali yang dipilih harus ada di database.
        bool dosenAda = await _db.Dosens.AnyAsync(d => d.DosenId == dto.DosenId);
        if (!dosenAda)
            return BadRequest(new { pesan = "Dosen wali yang dipilih tidak ditemukan." });

        // Validasi 2: NIM tidak boleh sama dengan mahasiswa lain.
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

    // UBAH DATA MAHASISWA (validasi sama seperti Create)
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, MahasiswaDto dto)
    {
        var mahasiswa = await _db.Mahasiswas.FindAsync(id);
        if (mahasiswa == null)
            return NotFound(new { pesan = $"Mahasiswa dengan ID {id} tidak ditemukan." });

        // Validasi 1: dosen wali baru harus ada di database.
        bool dosenAda = await _db.Dosens.AnyAsync(d => d.DosenId == dto.DosenId);
        if (!dosenAda)
            return BadRequest(new { pesan = "Dosen wali yang dipilih tidak ditemukan." });

        // Validasi 2: NIM tidak boleh sama dengan mahasiswa LAIN (kecuali dirinya sendiri).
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

    // HAPUS MAHASISWA
    // Langsung hapus, tidak perlu cek relasi: tabel Mahasiswas tidak dimiliki tabel lain.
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

    // Method untuk JOIN data: ambil data mahasiswa + data dosennya sekaligus.
    // NamaDosenWali = m.Dosen!.NamaDosen berarti "ambil nama dosen dari data dosen
    // yang terhubung dengan mahasiswa ini".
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
