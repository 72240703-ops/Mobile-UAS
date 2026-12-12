// ============================================================================
// PENJELASAN FILE: Data/LokalDbContext.cs                [BAGIAN 2: HybridApp]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   SQLite lokal untuk offline storage (bagian 8 PDF):
//     - JadwalCaches ....... cache jadwal terakhir yang berhasil diunduh
//     - KonsultasiCaches ... cache riwayat/status konsultasi terakhir
//     - DraftKonsultasis ... draft topik/deskripsi (tidak hilang saat app ditutup)
//     - AntreanSinkronisasins ... antrean check-in/pengajuan yang belum terkirim
//
//   Data tanggal/jam disimpan sebagai string (yyyy-MM-dd / HH:mm / ISO) agar
//   sederhana dan mudah diparse ulang di halaman. LocalId antrean auto increment.
// ============================================================================
using Microsoft.EntityFrameworkCore;

namespace AcademicHybridApp.Data;

public class LokalDbContext : DbContext
{
    public LokalDbContext(DbContextOptions<LokalDbContext> options)
        : base(options)
    {
    }

    public DbSet<JadwalCache> JadwalCaches => Set<JadwalCache>();
    public DbSet<KonsultasiCache> KonsultasiCaches => Set<KonsultasiCache>();
    public DbSet<DraftKonsultasi> DraftKonsultasis => Set<DraftKonsultasi>();
    public DbSet<AntreanSinkronisasi> AntreanSinkronisasins => Set<AntreanSinkronisasi>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<JadwalCache>().HasKey(x => x.JadwalKonsultasiId);
        modelBuilder.Entity<KonsultasiCache>().HasKey(x => x.KonsultasiId);

        // Satu draft per perangkat (Id = 1).
        modelBuilder.Entity<DraftKonsultasi>().HasKey(x => x.Id);
        modelBuilder.Entity<DraftKonsultasi>().Property(x => x.Id).ValueGeneratedNever();

        // Antrean sinkronisasi: LocalId auto increment.
        modelBuilder.Entity<AntreanSinkronisasi>().Property(x => x.LocalId).ValueGeneratedOnAdd();
        modelBuilder.Entity<AntreanSinkronisasi>().HasKey(x => x.LocalId);
    }
}

public class JadwalCache
{
    public int JadwalKonsultasiId { get; set; }
    public int DosenId { get; set; }
    public string NamaDosen { get; set; } = "";
    public string Tanggal { get; set; } = "";
    public string JamMulai { get; set; } = "";
    public string JamSelesai { get; set; } = "";
    public string Metode { get; set; } = "";
    public string Lokasi { get; set; } = "";
    public string? Keterangan { get; set; }
    public string StatusJadwal { get; set; } = "";
    public bool SudahDipesan { get; set; }
    public DateTime DiperbaruiUtc { get; set; }
}

public class KonsultasiCache
{
    public int KonsultasiId { get; set; }
    public int JadwalKonsultasiId { get; set; }
    public string TanggalJadwal { get; set; } = "";
    public string JamMulai { get; set; } = "";
    public string JamSelesai { get; set; } = "";
    public string Metode { get; set; } = "";
    public string Lokasi { get; set; } = "";
    public int DosenId { get; set; }
    public string NamaDosen { get; set; } = "";
    public int MahasiswaId { get; set; }
    public string NamaMahasiswa { get; set; } = "";
    public string Nim { get; set; } = "";
    public string Topik { get; set; } = "";
    public string Deskripsi { get; set; } = "";
    public string TanggalPengajuan { get; set; } = "";
    public string StatusKonsultasi { get; set; } = "";
    public string? AlasanPenolakan { get; set; }
    public string? CatatanDosen { get; set; }
    public string? WaktuCheckIn { get; set; }
    public double? LatitudeCheckIn { get; set; }
    public double? LongitudeCheckIn { get; set; }
    public double? AkurasiLokasi { get; set; }
}

public class DraftKonsultasi
{
    public int Id { get; set; } = 1;
    public int JadwalKonsultasiId { get; set; }
    public string Topik { get; set; } = "";
    public string Deskripsi { get; set; } = "";
    public string DiperbaruiUtc { get; set; } = "";
}

public class AntreanSinkronisasi
{
    public int LocalId { get; set; }
    public string EntityType { get; set; } = "";
    public int EntityId { get; set; }
    public string Operation { get; set; } = "";
    public string PayloadJson { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public string SyncStatus { get; set; } = "Pending";
    public int RetryCount { get; set; }
    public string? LastError { get; set; }
}