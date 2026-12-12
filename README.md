# Sistem Perwalian Akademik Mobile

Tugas Pengganti UTS Pemrograman Mobile 2026
Nama: [Nama lengkap]  |  NIM: [NIM]

## Deskripsi
Aplikasi ini merupakan pengembangan project UTS menjadi sistem perwalian akademik
mobile. Mahasiswa dapat melihat jadwal dosen wali, mengajukan konsultasi, melihat
status, dan melakukan check-in lokasi untuk konsultasi tatap muka. Dosen dapat
membuat jadwal, menyetujui/menolak permohonan, serta menyimpan hasil konsultasi.

Frontend tidak mengakses database server secara langsung; seluruh data utama lewat
REST API. Saat API tidak tersedia, aplikasi tetap menampilkan cache terakhir,
menyimpan draft, dan mengantrekan pengajuan/check-in untuk sinkronisasi manual.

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
   dan berisi data uji dosen serta mahasiswa.
3. Buka http://localhost:5080/swagger untuk menguji endpoint.
4. Jalankan AcademicHybridApp (target Windows Machine).
   Atau set Multiple Startup Projects untuk keduanya.

## Endpoint
Dosen     : GET /api/dosen, GET /api/dosen/{id}, POST, PUT /{id}, DELETE /{id}
Mahasiswa : GET /api/mahasiswa[?cari=], GET /api/mahasiswa/{id}, POST, PUT /{id},
            DELETE /{id}
Jadwal    : GET /api/jadwal-konsultasi, GET /api/jadwal-konsultasi/{id}, POST,
            PUT /api/jadwal-konsultasi/{id}, DELETE /api/jadwal-konsultasi/{id}
            GET /api/dosen/{dosenId}/jadwal-konsultasi[/tersedia]
Konsultasi: GET /api/konsultasi/{id}, POST /api/konsultasi, PUT status,
            POST /api/konsultasi/{id}/check-in
            GET /api/mahasiswa/{id}/konsultasi dan /api/dosen/{id}/konsultasi

## Aturan bisnis
- NIDN dan NIM harus unik (409 Conflict jika duplikat)
- Angkatan 2020 sampai 2026
- Dosen yang masih menjadi dosen wali tidak dapat dihapus (409 Conflict)

## Fitur bonus
- Pencarian mahasiswa berdasarkan NIM atau nama (lewat API)
- Dashboard ringkas jumlah dosen dan mahasiswa
- Cache jadwal/riwayat, draft SQLite, antrean sinkronisasi, dan indikator online/offline
- Geolocation + permission lokasi untuk check-in konsultasi tatap muka

## Alur pengguna
1. Buka **Pilih Pengguna**, lalu pilih mode mahasiswa atau dosen.
2. Mahasiswa: **Pilih Jadwal** -> **Ajukan Konsultasi** -> menunggu persetujuan ->
   **Konsultasi Saya** -> check-in/lihat hasil.
3. Dosen: **Jadwal Saya** -> buat slot -> **Permohonan** -> setujui/tolak ->
   isi catatan dan selesaikan konsultasi.
4. Jika offline, gunakan **Simpan Draft** atau lakukan check-in; buka
   **Sinkronisasi** setelah API/koneksi kembali.

## Pengujian online/offline
- Jalankan aplikasi dengan API aktif untuk menguji CRUD, jadwal, status, dan relasi.
- Matikan API, buka halaman yang pernah dimuat, lalu pastikan cache dan indikator
  Offline tampil.
- Buat draft, tutup/restart aplikasi, lalu lanjutkan dari menu Draft Offline.
- Untuk check-in Android, izinkan lokasi dan lakukan pada hari konsultasi dalam
  rentang 30 menit sebelum sampai 60 menit setelah jam mulai.

## Data uji
Tidak ada akun login. Data awal dibuat otomatis (lihat AcademicDbContext.cs).

## Sumber dan alat bantu
- Dokumentasi resmi Microsoft (ASP.NET Core, EF Core, .NET MAUI Blazor Hybrid)
- Panduan UTS Pemrograman Mobile 2026

## Penjelasan per file (BAGIAN 1 & 2)
Setiap file source di proyek ini sudah diberi komentar header berisi "Fungsi Utama"
beserta penjelasan per baris/anggota. Komentar itu diambil dari
`penjelasanmobile.docx` (D:\Semester5UKDW\P mobile). File yang tidak bisa diberi
komentar karena formatnya JSON didokumentasikan di sini:

### appsettings.json
File konfigurasi utama API. JSON tidak mengizinkan komentar, jadi penjelasannya di sini.
- `ConnectionStrings:DefaultConnection = "Data Source=academic.db"`
  -> nama koneksi + file database SQLite (academic.db)
- `Logging:LogLevel:Default = "Information"`
  -> level default: catat semua informasi
- `Logging:LogLevel:Microsoft.AspNetCore = "Warning"`
  -> untuk framework ASP.NET Core: hanya catat warning ke atas
- `AllowedHosts = "*"`
  -> boleh diakses dari host mana saja

### Properties/launchSettings.json
Pengaturan untuk menjalankan project di Visual Studio. Tidak dipakai di production.
Berisi profile konfigurasi seperti `http` (commandName: Project) yang menjalankan API
di `http://0.0.0.0:5080` dengan environment `Development`.

## BAGIAN 3: Ringkasan

### Alur lengkap request (halaman /dosen sampai data muncul)
1.  User buka halaman `/dosen`
    -> Blazor panggil DosenList.razor
2.  DosenList.OnInitializedAsync()
    -> Blazor otomatis panggil ini saat halaman dimuat
3.  DosenList.MuatData()
    -> Panggil DosenSvc.GetAllAsync(kataCari)
4.  DosenService.GetAllAsync()
    -> Build URL: `api/dosen` atau `api/dosen?cari=anita`
    -> Kirim GET request via HttpClient
5.  HTTP Request terbang ke backend: `GET /api/dosen?cari=anita`
6.  DosenController.GetAll(cari)
    -> Terima request, filter data dosen
7.  AcademicDbContext
    -> Eksekusi SQL: SELECT * FROM Dosens WHERE NamaDosen LIKE '%anita%'
8.  SQLite Database (academic.db) -> return data mentah
9.  DosenController
    -> Ubah data ke format DosenDto
    -> Return JSON: [{ "dosenId": 1, "nidn": "0512345678", ... }]
10. HTTP Response terbang balik ke frontend -> JSON body berisi array dosen
11. DosenService.GetAllAsync()
    -> Parse JSON -> List<DosenModel>
    -> Wrap ke ApiResult.Ok(data)
12. DosenList.MuatData()
    -> hasil.Sukses = true, daftar = hasil.Data
13. Blazor re-render UI -> layar menampilkan tabel dosen

### Perbedaan Model, DTO, DbContext
| Aspek | Model (Dosen/Mahasiswa) | DTO (DosenDto/MahasiswaDto) | DbContext (AcademicDbContext) |
|---|---|---|---|
| Siapa | Class yang merepresentasikan tabel di database | Class wadah untuk kirim/terima data via API | Class pengelola koneksi database |
| Fungsi | Mapping tabel, relasi, navigation property | Kontrak API, validasi input, serialization | Query, insert, update, delete, migration |
| Dipakai di | Backend saja (Controller <-> DB) | Backend <-> Frontend (HTTP) | Backend saja |

Kenapa DTO dipisah dari Model?
- Model punya data yang tidak perlu dikirim ke frontend (seperti List<Mahasiswa>)
- DTO murni hanya untuk pertukaran data, tidak ada logika di dalamnya
- Validasi di DTO bisa beda dari Model (frontend lebih ketat)
- Contoh: MahasiswaDto punya NamaDosenWali yang tidak ada di tabel Mahasiswas
- Kalau digabung, setiap perubahan schema DB berpengaruh ke API contract

### Migrations & SeedData15
- Fungsi Migrations: version control untuk database. Setiap perubahan model
  di-capture jadi file C#.
- Kenapa namanya SeedData15: karena migration ini sekalian membuat 15 data
  dosen + 15 mahasiswa.
- Cara kerja saat startup:
  1. Program.cs -> context.Database.Migrate()
  2. Cek __EFMigrationsHistory: migration SeedData15 sudah belum?
  3. Belum -> eksekusi Up() (CREATE TABLE + INSERT 15+15 data + CREATE INDEX)
  4. Sudah -> skip

### Program.cs vs MauiProgram.cs
| Aspek | Program.cs (AcademicApi) | MauiProgram.cs (AcademicHybridApp) |
|---|---|---|
| Siapa | Entry point backend | Entry point frontend |
| Konfigurasi | UseUrls 0.0.0.0:5080 | HttpClient BaseAddress localhost:5080 |
| DI | AddDbContext, AddControllers, AddCors | AddHttpClient, AddServices |
| Migration | Database.Migrate() + seed | Tidak ada |
| Output | REST API server | Mobile app (APK) |

Hubungan: MauiProgram.cs menyiapkan HttpClient untuk menemukan Program.cs.

### Diagram hubungan antar kelas
```
+---------------------------------------------------------------------+
|                  ACADEMICHYBRIDAPP (Frontend)                        |
|                                                                     |
|  +-------------+     +--------------+     +-------------------+      |
|  |  DosenList  |---->| DosenService |---->|   ApiHelper.cs    |      |
|  |  DosenForm  |     |              |     |  (baca error)     |      |
|  +-------------+     +--------------+     +-------------------+      |
|         |                    |                       |               |
|         | inject             | inject                 | static        |
|         v                    v                       v               |
|  +-------------------------------------------------------------+   |
|  |              HttpClient (Singleton)                           |   |
|  |         BaseAddress: http://localhost:5080/                   |   |
|  +-------------------------------------------------------------+   |
|                           |                                         |
|                           | HTTP GET/POST/PUT/DELETE                 |
+---------------------------+-----------------------------------------+
                            |
                            v
+-------------------------------------------------------------------+
|                     ACADEMICAPI (Backend)                         |
|                                                                   |
|  +----------------+     +------------------+     +--------------+  |
|  | DosenController |---->| AcademicDbContext|---->|  SQLite DB   |  |
|  | MahasiswaCtrl  |     |  (EF Core)       |     | academic.db  |  |
|  +----------------+     +------------------+     +--------------+  |
|         |                        |                                |
|         | return DTO            | query/insert/update/delete      |
|         v                        v                                |
|  +----------------+     +------------------+                      |
|  |   DosenDto     |     |  Dosen (Model)   |                      |
|  |   MahasiswaDto |     |  Mahasiswa(Model) |                      |
|  +----------------+     +------------------+                      |
|                                                                   |
|  +------------------------------------------------------------+  |
|  |  Program.cs: UseUrls -> AddDbContext -> MapControllers -> Run|  |
|  +------------------------------------------------------------+  |
+-------------------------------------------------------------------+

Legenda:
  --->  = memanggil / inject
  ---   = HTTP request/response
```

