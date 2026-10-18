# Sistem Informasi Akademik Sederhana (CRUD Dosen dan Mahasiswa)

Tugas Pengganti UTS Pemrograman Mobile 2026
Nama: [Nama lengkap]  |  NIM: [NIM]

## Deskripsi
Aplikasi untuk mengelola data dosen dan mahasiswa. Setiap mahasiswa memiliki satu
dosen wali; satu dosen dapat menjadi wali banyak mahasiswa. Frontend tidak mengakses
database langsung, semua data lewat REST API.

## Teknologi
- ASP.NET Core Web API (.NET 10) + Entity Framework Core + SQLite
- .NET MAUI Blazor Hybrid (.NET 10)
- OpenAPI bawaan ASP.NET Core (pengganti Swashbuckle yang tidak kompatibel dengan .NET 10)

## Struktur
- AcademicApi/        : backend (Controllers, DTOs, Models, Data, Migrations)
- AcademicHybridApp/  : frontend (Components, Models, Services, wwwroot)

## Prasyarat
- Visual Studio 2026 dengan workload "ASP.NET and web development" dan
  ".NET Multi-platform App UI development"
- .NET 10 SDK
- Windows Developer Mode aktif (untuk menjalankan target Windows)

## Konfigurasi
- Connection string: AcademicApi/appsettings.json (Data Source=academic.db)
- Alamat API backend: http://localhost:5080
- Base address API di frontend: AcademicHybridApp/MauiProgram.cs
  (Windows: http://localhost:5080/, emulator Android: http://10.0.2.2:5080/)

## Cara menjalankan
1. Buka UTS_Akademik.slnx di Visual Studio.
2. Jalankan AcademicApi. Database academic.db dibuat otomatis lewat migration
   dan berisi 3 dosen dan 5 mahasiswa.
3. Buka http://localhost:5080/swagger untuk menguji endpoint.
4. Jalankan AcademicHybridApp (target Windows Machine).
   Atau set Multiple Startup Projects untuk keduanya.

## Endpoint
Dosen     : GET /api/dosen, GET /api/dosen/{id}, POST, PUT /{id}, DELETE /{id}
Mahasiswa : GET /api/mahasiswa[?cari=], GET /api/mahasiswa/{id}, POST, PUT /{id},
            DELETE /{id}

## Aturan bisnis
- NIDN dan NIM harus unik (409 Conflict jika duplikat)
- Angkatan 2020 sampai 2026
- Dosen yang masih menjadi dosen wali tidak dapat dihapus (409 Conflict)

## Fitur bonus
- Pencarian mahasiswa berdasarkan NIM atau nama (lewat API)
- Dashboard ringkas jumlah dosen dan mahasiswa

## Data uji
Tidak ada akun login. Data awal dibuat otomatis (lihat AcademicDbContext.cs).

## Sumber dan alat bantu
- Dokumentasi resmi Microsoft (ASP.NET Core, EF Core, .NET MAUI Blazor Hybrid)
- Panduan UTS Pemrograman Mobile 2026
