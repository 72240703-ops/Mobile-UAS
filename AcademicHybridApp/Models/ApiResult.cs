// ============================================================================
// PENJELASAN FILE: Models/ApiResult.cs                [BAGIAN 2: AcademicHybridApp]
// Sumber penjelasan: penjelasanmobile.docx
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Wrapper standar untuk semua response dari service. Ada 2 versi:
//   dengan dan tanpa data.
//
//   ApiResult (tanpa data) ......... dipakai untuk operasi tambah / ubah / hapus
//     Sukses (bool) ............... apakah operasi berhasil
//     Pesan (string) .............. pesan sukses/gagal untuk user
//     Ok(pesan) / Gagal(pesan) .... factory method supaya kode pemanggil ringkas
//
//   ApiResult<T> (dengan data) .... dipakai untuk operasi get (daftar / satu data)
//     Sukses (bool), Pesan (string), Data (T?)
//     Ok(data) / Gagal(pesan)
//
//   Alasan dipakai: halaman hanya perlu cek satu pola hasil
//   (hasil.Sukses / hasil.Pesan / hasil.Data) untuk semua operasi API.
// ============================================================================
namespace AcademicHybridApp.Models;

// Hasil operasi tanpa data (tambah, ubah, hapus)
public class ApiResult
{
    public bool Sukses { get; set; }
    public string Pesan { get; set; } = "";

    public static ApiResult Ok(string pesan) => new() { Sukses = true, Pesan = pesan };
    public static ApiResult Gagal(string pesan) => new() { Sukses = false, Pesan = pesan };
}

// Hasil operasi yang membawa data (ambil daftar / ambil satu data)
public class ApiResult<T>
{
    public bool Sukses { get; set; }
    public string Pesan { get; set; } = "";
    public T? Data { get; set; }

    public static ApiResult<T> Ok(T data) => new() { Sukses = true, Data = data };
    public static ApiResult<T> Gagal(string pesan) => new() { Sukses = false, Pesan = pesan };
}
