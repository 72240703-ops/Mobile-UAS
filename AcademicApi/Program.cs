// ============================================================================
// PENJELASAN FILE: Program.cs (AcademicApi)             [BAGIAN 1: AcademicApi]
// Sumber penjelasan: penjelasanmobile.docx
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Ini adalah "nyawa" dari API. Semua konfigurasi ada di sini.
//   Method ini yang pertama kali jalan saat API di-start.
//
//   using statements .............................. import namespace
//   WebApplication.CreateBuilder(args) ............ buat aplikasi web
//   UseUrls("http://0.0.0.0:5080") ................ listen di semua IP, port 5080
//                                                  (agar bisa diakses device mobile)
//   AddControllers() + ConfigureApiBehaviorOptions . daftarkan controller +
//                                                  custom error response { pesan }
//   AddOpenApi() .................................. OpenAPI (Swagger) bawaan .NET
//   AddDbContext<AcademicDbContext> (UseSqlite) .... daftarkan DbContext + SQLite
//   AddCors("AllowAll") ........................... CORS policy AllowAll
//   builder.Build() ............................... build aplikasi
//   using (var scope = ...) Database.Migrate() ..... jalankan migration + seed data
//   app.Environment.IsDevelopment() -> MapOpenApi()  OpenAPI hanya di dev
//   app.UseCors / UseAuthorization / UseStaticFiles / MapControllers .. middleware
//   app.Run() ..................................... jalankan aplikasi
//
//   Alur startup migration:
//     Program.cs -> context.Database.Migrate()
//     -> cek __EFMigrationsHistory: migration SeedData15 sudah belum?
//     -> belum  -> eksekusi Up()  : CREATE TABLE + INSERT 15+15 data + CREATE INDEX
//     -> sudah  -> skip
// ============================================================================
using AcademicApi.Data;
using AcademicApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Listen di semua network interface (0.0.0.0) agar bisa diakses dari device mobile
builder.WebHost.UseUrls("http://0.0.0.0:5080");

// Add services to the container.
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var daftarError = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);

            return new BadRequestObjectResult(new { pesan = string.Join(" ", daftarError) });
        };
    });

// OpenAPI bawaan ASP.NET Core (pengganti Swashbuckle yang tidak kompatibel dengan .NET 10)
builder.Services.AddOpenApi();

// DbContext dengan SQLite
builder.Services.AddDbContext<AcademicDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// CORS untuk mobile app
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Seed data + migration otomatis saat aplikasi mulai
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AcademicDbContext>();
    context.Database.Migrate();

    if (!context.Dosens.Any())
    {
        var dosenList = new List<Dosen>
        {
            new Dosen { Nidn = "0512345678", NamaDosen = "Dr. Anita Wijaya", Email = "anita@kampus.ac.id", Prodi = "Sistem Informasi" },
            new Dosen { Nidn = "0523456789", NamaDosen = "Budi Hartono, M.Kom.", Email = "budi.hartono@kampus.ac.id", Prodi = "Informatika" },
            new Dosen { Nidn = "0534567890", NamaDosen = "Citra Lestari, M.T.", Email = "citra@kampus.ac.id", Prodi = "Sistem Informasi" }
        };
        context.Dosens.AddRange(dosenList);
        context.SaveChanges();
    }

    if (!context.Mahasiswas.Any())
    {
        var mahasiswaList = new List<Mahasiswa>
        {
            new Mahasiswa { Nim = "72230001", NamaMahasiswa = "Budi Santoso", Email = "budi@student.kampus.ac.id", Angkatan = 2023, DosenId = 1 },
            new Mahasiswa { Nim = "72230002", NamaMahasiswa = "Dewi Anggraini", Email = "dewi@student.kampus.ac.id", Angkatan = 2023, DosenId = 1 },
            new Mahasiswa { Nim = "72240003", NamaMahasiswa = "Eko Prasetyo", Email = "eko@student.kampus.ac.id", Angkatan = 2024, DosenId = 2 },
            new Mahasiswa { Nim = "72240004", NamaMahasiswa = "Fitri Handayani", Email = "fitri@student.kampus.ac.id", Angkatan = 2024, DosenId = 3 },
            new Mahasiswa { Nim = "72250005", NamaMahasiswa = "Gilang Ramadhan", Email = "gilang@student.kampus.ac.id", Angkatan = 2025, DosenId = 2 }
        };
        context.Mahasiswas.AddRange(mahasiswaList);
        context.SaveChanges();
    }
}

// Middleware
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.UseStaticFiles();
app.MapControllers();

app.Run();
