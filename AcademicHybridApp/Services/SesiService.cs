// ============================================================================
// PENJELASAN FILE: Services/SesiService.cs               [BAGIAN 2: HybridApp]
// Sumber penjelasan: Project_Akhir_Semester_Pemrograman_Mobile_Blazor_Hybrid.pdf
// ----------------------------------------------------------------------------
// Fungsi Utama:
//   Menyimpan identitas pengguna aktif (mode demo tanpa login) di
//   Preferences.Default sesuai PDF poin 3: ActiveUserType,
//   ActiveDosenId, dan ActiveMahasiswaId.
//
//   Tipe: "Mahasiswa" atau "Dosen". Halaman memeriksa MahasiswaAktif/DosenAktif
//   dan mengarahkan ke /pilih-pengguna bila belum ada mode.
// ============================================================================
using Microsoft.Maui.Essentials;

namespace AcademicHybridApp.Services;

public class SesiService
{
    private const string KeyTipe = "active_user_type";
    private const string KeyNama = "active_user_name";
    private const string KeyDosen = "active_dosen_id";
    private const string KeyMahasiswa = "active_mahasiswa_id";

    public event Action? Berubah;

    public string? Tipe => Preferences.Default.Get(KeyTipe, "");

    public string NamaAktif => Preferences.Default.Get(
        KeyNama,
        Tipe switch
        {
            "Mahasiswa" => "Mahasiswa",
            "Dosen" => "Dosen",
            _ => "Petugas Akademik"
        });

    public int DosenId => Preferences.Default.Get(KeyDosen, 0);

    public int MahasiswaId => Preferences.Default.Get(KeyMahasiswa, 0);

    public bool MahasiswaAktif => Tipe == "Mahasiswa" && MahasiswaId > 0;

    public bool DosenAktif => Tipe == "Dosen" && DosenId > 0;

    // Saat belum memilih mahasiswa/dosen, aplikasi berjalan sebagai
    // Petugas Akademik agar data master tetap bisa dikelola.
    public bool PetugasAktif => string.IsNullOrWhiteSpace(Tipe) || Tipe == "Petugas";

    public void MasukMahasiswa(int mahasiswaId, string? nama = null)
    {
        Preferences.Default.Set(KeyTipe, "Mahasiswa");
        Preferences.Default.Set(KeyNama, string.IsNullOrWhiteSpace(nama) ? "Mahasiswa" : nama);
        Preferences.Default.Set(KeyMahasiswa, mahasiswaId);
        Preferences.Default.Set(KeyDosen, 0);
        Berubah?.Invoke();
    }

    public void MasukDosen(int dosenId, string? nama = null)
    {
        Preferences.Default.Set(KeyTipe, "Dosen");
        Preferences.Default.Set(KeyNama, string.IsNullOrWhiteSpace(nama) ? "Dosen" : nama);
        Preferences.Default.Set(KeyDosen, dosenId);
        Preferences.Default.Set(KeyMahasiswa, 0);
        Berubah?.Invoke();
    }

    public void MasukPetugas()
    {
        Preferences.Default.Set(KeyTipe, "Petugas");
        Preferences.Default.Set(KeyNama, "Petugas Akademik");
        Preferences.Default.Set(KeyDosen, 0);
        Preferences.Default.Set(KeyMahasiswa, 0);
        Berubah?.Invoke();
    }

    public void Keluar()
    {
        Preferences.Default.Remove(KeyTipe);
        Preferences.Default.Remove(KeyNama);
        Preferences.Default.Remove(KeyDosen);
        Preferences.Default.Remove(KeyMahasiswa);
        Berubah?.Invoke();
    }
}
