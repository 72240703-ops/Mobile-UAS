// ============================================================================
// PENJELASAN FILE: Services/NotifikasiService.cs      [BAGIAN 2: AcademicHybridApp]
// Sumber penjelasan: penjelasanmobile.docx
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Menyimpan pesan sementara untuk notifikasi antar halaman.
//   Didaftarkan sebagai SINGLETON, jadi satu instance dipakai semua halaman.
//
//   Atur(pesan, sukses) .. simpan pesan + status sukses/gagal
//   Ambil() ............. mengambil pesan lalu MENGHAPUS-nya,
//                         jadi pesan hanya tampil sekali.
//                         Return tuple (string? Pesan, bool Sukses).
//
//   Contoh alur: Form Simpan sukses -> Notif.Atur("...", true) -> NavigateTo("mahasiswa")
//                -> MahasiswaList.OnInitializedAsync -> Notif.Ambil() -> tampilkan banner
// ============================================================================
namespace AcademicHybridApp.Services;

// Menyimpan pesan sementara agar bisa ditampilkan di halaman berikutnya,
// misalnya setelah form Tambah selesai lalu kembali ke daftar.
public class NotifikasiService
{
    private string? _pesan;
    private bool _sukses;

    public void Atur(string pesan, bool sukses)
    {
        _pesan = pesan;
        _sukses = sukses;
    }

    // Mengambil pesan lalu menghapusnya (hanya tampil sekali)
    public (string? Pesan, bool Sukses) Ambil()
    {
        var hasil = (_pesan, _sukses);
        _pesan = null;
        return hasil;
    }
}
