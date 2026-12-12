// ============================================================================
// PENJELASAN FILE: Data/AcademicDbContext.cs              [BAGIAN 1: AcademicApi]
// Sumber penjelasan: penjelasanmobile.docx
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   File ini adalah "peta" dari database. Dia tahu tabel apa saja yang ada,
//   kolomnya apa, dan bagaimana hubungan antar tabel.
//
//   public DbSet<Dosen> Dosens ............... tabel Dosens
//   public DbSet<Mahasiswa> Mahasiswas ....... tabel Mahasiswas
//   OnModelCreating(ModelBuilder) ............ konfigurasi model + seed data
//     -> HasIndex(Nidn).IsUnique() .......... NIDN dosen harus unik
//     -> HasIndex(Nim).IsUnique() ........... NIM mahasiswa harus unik
//     -> relasi Mahasiswa -> Dosen (lihat komentar di OnModelCreating)
//     -> HasData(...) ....................... seed data awal: 15 dosen + 15 mahasiswa
// ============================================================================
using AcademicApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AcademicApi.Data;

public class AcademicDbContext : DbContext
{
    public AcademicDbContext(DbContextOptions<AcademicDbContext> options)
        : base(options)
    {
    }

    public DbSet<Dosen> Dosens => Set<Dosen>();
    public DbSet<Mahasiswa> Mahasiswas => Set<Mahasiswa>();
    public DbSet<JadwalKonsultasi> JadwalKonsultasis => Set<JadwalKonsultasi>();
    public DbSet<Konsultasi> Konsultasis => Set<Konsultasi>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // NIDN harus unik: tidak boleh ada dua dosen dengan NIDN sama.
        modelBuilder.Entity<Dosen>().HasIndex(d => d.Nidn).IsUnique();
        // NIM harus unik: tidak boleh ada dua mahasiswa dengan NIM sama.
        modelBuilder.Entity<Mahasiswa>().HasIndex(m => m.Nim).IsUnique();

        // === KONFIGURASI RELASI Mahasiswa -> Dosen (one-to-many) ===
        modelBuilder.Entity<Mahasiswa>()
            .HasOne(m => m.Dosen)              // setiap mahasiswa punya SATU dosen (dosen wali)
            .WithMany(d => d.Mahasiswas)       // setiap dosen punya BANYAK mahasiswa
            .HasForeignKey(m => m.DosenId)     // kolom foreign key di tabel Mahasiswa = DosenId
            .OnDelete(DeleteBehavior.Restrict); // kalau dosen dihapus tapi masih punya mahasiswa -> tolak (RESTRICT)

        // === KONFIGURASI RELASI JadwalKonsultasi -> Dosen (one-to-many) ===
        modelBuilder.Entity<JadwalKonsultasi>()
            .HasOne(j => j.Dosen)              // satu dosen bisa punya banyak jadwal
            .WithMany(d => d.JadwalKonsultasis) // dosen punya daftar jadwalnya
            .HasForeignKey(j => j.DosenId)      // FK di tabel JadwalKonsultasis
            .OnDelete(DeleteBehavior.Restrict); // jangan hapus dosen yang punya jadwal

        // === KONFIGURASI RELASI Konsultasi -> Jadwal (many-to-one) ===
        // Satu jadwal hanya boleh dipakai satu mahasiswa, sehingga JadwalKonsultasiId
        // di tabel Konsultasis harus unik (1 jadwal : 0..1 konsultasi).
        modelBuilder.Entity<Konsultasi>()
            .HasOne(k => k.Jadwal)
            .WithMany()
            .HasForeignKey(k => k.JadwalKonsultasiId)
            .OnDelete(DeleteBehavior.Restrict); // jadwal yang dipakai tidak bisa dihapus

        // === KONFIGURASI RELASI Konsultasi -> Mahasiswa (many-to-one) ===
        modelBuilder.Entity<Konsultasi>()
            .HasOne(k => k.Mahasiswa)
            .WithMany(m => m.Konsultasis)
            .HasForeignKey(k => k.MahasiswaId)
            .OnDelete(DeleteBehavior.Cascade); // menghapus mahasiswa juga menghapus konsulasinya

        // Unique: satu jadwal hanya boleh memiliki SATU konsultasi aktif
        // (Diajukan/Disetujui). Konsultasi yang Ditolak/Dibatalkan/Selesai
        // tidak menghambat jadwal dipakai lagi (mis. setelah penolakan/pembatalan).
        modelBuilder.Entity<Konsultasi>()
            .HasIndex(k => k.JadwalKonsultasiId)
            .IsUnique()
            .HasFilter("\"StatusKonsultasi\" IN ('Diajukan', 'Disetujui')")
            .HasDatabaseName("UX_Konsultasi_Jadwal_Actif");

        // Unique: satu mahasiswa tidak boleh mengajukan konsultasi dua kali
        // untuk jadwal yang sama (kombinasi MahasiswaId + JadwalKonsultasiId).
        modelBuilder.Entity<Konsultasi>()
            .HasIndex(k => new { k.MahasiswaId, k.JadwalKonsultasiId })
            .IsUnique()
            .HasDatabaseName("UX_Konsultasi_Mahasiswa_Jadwal");

        // Indeks pendukung query riwayat per mahasiswa/dosen dan status.
        modelBuilder.Entity<Konsultasi>().HasIndex(k => k.MahasiswaId);
        modelBuilder.Entity<Konsultasi>().HasIndex(k => k.StatusKonsultasi);

        // Seed: 15 dosen
        modelBuilder.Entity<Dosen>().HasData(
            new Dosen { DosenId = 1, Nidn = "0512345678", NamaDosen = "Dr. Anita Wijaya", Email = "anita@kampus.ac.id", Prodi = "Sistem Informasi" },
            new Dosen { DosenId = 2, Nidn = "0523456789", NamaDosen = "Budi Hartono, M.Kom.", Email = "budi.hartono@kampus.ac.id", Prodi = "Informatika" },
            new Dosen { DosenId = 3, Nidn = "0534567890", NamaDosen = "Citra Lestari, M.T.", Email = "citra@kampus.ac.id", Prodi = "Sistem Informasi" },
            new Dosen { DosenId = 4, Nidn = "0545678901", NamaDosen = "Dr. Dewi Anggraini", Email = "dewi.a@kampus.ac.id", Prodi = "Teknik Informatika" },
            new Dosen { DosenId = 5, Nidn = "0556789012", NamaDosen = "Eko Prasetyo, M.Sc.", Email = "eko@kampus.ac.id", Prodi = "Sistem Informasi" },
            new Dosen { DosenId = 6, Nidn = "0567890123", NamaDosen = "Fitri Handayani, M.Kom.", Email = "fitri@kampus.ac.id", Prodi = "Informatika" },
            new Dosen { DosenId = 7, Nidn = "0578901234", NamaDosen = "Gilang Ramadhan, M.T.", Email = "gilang@kampus.ac.id", Prodi = "Teknik Informatika" },
            new Dosen { DosenId = 8, Nidn = "0589012345", NamaDosen = "Dr. Hana Kusuma", Email = "hana@kampus.ac.id", Prodi = "Sistem Informasi" },
            new Dosen { DosenId = 9, Nidn = "0590123456", NamaDosen = "Irfan Maulana, M.Kom.", Email = "irfan@kampus.ac.id", Prodi = "Informatika" },
            new Dosen { DosenId = 10, Nidn = "0601234567", NamaDosen = "Dr. Joko Santoso", Email = "joko@kampus.ac.id", Prodi = "Teknik Informatika" },
            new Dosen { DosenId = 11, Nidn = "0612345678", NamaDosen = "Kurniawan Adi, M.Sc.", Email = "kurniawan@kampus.ac.id", Prodi = "Sistem Informasi" },
            new Dosen { DosenId = 12, Nidn = "0623456789", NamaDosen = "Dr. Lestari Indah", Email = "lestari.i@kampus.ac.id", Prodi = "Informatika" },
            new Dosen { DosenId = 13, Nidn = "0634567890", NamaDosen = "Made Wira, M.Kom.", Email = "made@kampus.ac.id", Prodi = "Teknik Informatika" },
            new Dosen { DosenId = 14, Nidn = "0645678901", NamaDosen = "Dr. Nia Rahmawati", Email = "nia@kampus.ac.id", Prodi = "Sistem Informasi" },
            new Dosen { DosenId = 15, Nidn = "0656789012", NamaDosen = "Oscar Nugraha, M.T.", Email = "oscar@kampus.ac.id", Prodi = "Informatika" });

        // Seed: 15 mahasiswa
        modelBuilder.Entity<Mahasiswa>().HasData(
            new Mahasiswa { MahasiswaId = 1, Nim = "72230001", NamaMahasiswa = "Budi Santoso", Email = "budi@student.kampus.ac.id", Angkatan = 2023, DosenId = 1 },
            new Mahasiswa { MahasiswaId = 2, Nim = "72230002", NamaMahasiswa = "Dewi Anggraini", Email = "dewi@student.kampus.ac.id", Angkatan = 2023, DosenId = 1 },
            new Mahasiswa { MahasiswaId = 3, Nim = "72230003", NamaMahasiswa = "Eko Prasetyo", Email = "eko@student.kampus.ac.id", Angkatan = 2023, DosenId = 2 },
            new Mahasiswa { MahasiswaId = 4, Nim = "72230004", NamaMahasiswa = "Fitri Handayani", Email = "fitri@student.kampus.ac.id", Angkatan = 2023, DosenId = 2 },
            new Mahasiswa { MahasiswaId = 5, Nim = "72230005", NamaMahasiswa = "Gilang Ramadhan", Email = "gilang@student.kampus.ac.id", Angkatan = 2023, DosenId = 3 },
            new Mahasiswa { MahasiswaId = 6, Nim = "72240006", NamaMahasiswa = "Hana Kusuma", Email = "hana@student.kampus.ac.id", Angkatan = 2024, DosenId = 3 },
            new Mahasiswa { MahasiswaId = 7, Nim = "72240007", NamaMahasiswa = "Irfan Maulana", Email = "irfan@student.kampus.ac.id", Angkatan = 2024, DosenId = 4 },
            new Mahasiswa { MahasiswaId = 8, Nim = "72240008", NamaMahasiswa = "Joko Santoso", Email = "joko@student.kampus.ac.id", Angkatan = 2024, DosenId = 4 },
            new Mahasiswa { MahasiswaId = 9, Nim = "72240009", NamaMahasiswa = "Kurniawan Adi", Email = "kurniawan@student.kampus.ac.id", Angkatan = 2024, DosenId = 5 },
            new Mahasiswa { MahasiswaId = 10, Nim = "72250010", NamaMahasiswa = "Lestari Indah", Email = "lestari@student.kampus.ac.id", Angkatan = 2025, DosenId = 5 },
            new Mahasiswa { MahasiswaId = 11, Nim = "72250011", NamaMahasiswa = "Made Wira", Email = "made@student.kampus.ac.id", Angkatan = 2025, DosenId = 6 },
            new Mahasiswa { MahasiswaId = 12, Nim = "72250012", NamaMahasiswa = "Nia Rahmawati", Email = "nia@student.kampus.ac.id", Angkatan = 2025, DosenId = 6 },
            new Mahasiswa { MahasiswaId = 13, Nim = "72260013", NamaMahasiswa = "Oscar Nugraha", Email = "oscar@student.kampus.ac.id", Angkatan = 2026, DosenId = 7 },
            new Mahasiswa { MahasiswaId = 14, Nim = "72260014", NamaMahasiswa = "Putri Ayu Lestari", Email = "putri@student.kampus.ac.id", Angkatan = 2026, DosenId = 7 },
            new Mahasiswa { MahasiswaId = 15, Nim = "72260015", NamaMahasiswa = "Rizky Pratama", Email = "rizky@student.kampus.ac.id", Angkatan = 2026, DosenId = 8 });
    }
}
