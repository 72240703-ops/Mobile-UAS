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
