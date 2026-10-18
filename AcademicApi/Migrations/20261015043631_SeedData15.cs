using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AcademicApi.Migrations
{
    /// <inheritdoc />
    public partial class SeedData15 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Dosens",
                columns: table => new
                {
                    DosenId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nidn = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    NamaDosen = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Prodi = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dosens", x => x.DosenId);
                });

            migrationBuilder.CreateTable(
                name: "Mahasiswas",
                columns: table => new
                {
                    MahasiswaId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nim = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    NamaMahasiswa = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Angkatan = table.Column<int>(type: "INTEGER", nullable: false),
                    DosenId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mahasiswas", x => x.MahasiswaId);
                    table.ForeignKey(
                        name: "FK_Mahasiswas_Dosens_DosenId",
                        column: x => x.DosenId,
                        principalTable: "Dosens",
                        principalColumn: "DosenId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Dosens",
                columns: new[] { "DosenId", "Email", "NamaDosen", "Nidn", "Prodi" },
                values: new object[,]
                {
                    { 1, "anita@kampus.ac.id", "Dr. Anita Wijaya", "0512345678", "Sistem Informasi" },
                    { 2, "budi.hartono@kampus.ac.id", "Budi Hartono, M.Kom.", "0523456789", "Informatika" },
                    { 3, "citra@kampus.ac.id", "Citra Lestari, M.T.", "0534567890", "Sistem Informasi" },
                    { 4, "dewi.a@kampus.ac.id", "Dr. Dewi Anggraini", "0545678901", "Teknik Informatika" },
                    { 5, "eko@kampus.ac.id", "Eko Prasetyo, M.Sc.", "0556789012", "Sistem Informasi" },
                    { 6, "fitri@kampus.ac.id", "Fitri Handayani, M.Kom.", "0567890123", "Informatika" },
                    { 7, "gilang@kampus.ac.id", "Gilang Ramadhan, M.T.", "0578901234", "Teknik Informatika" },
                    { 8, "hana@kampus.ac.id", "Dr. Hana Kusuma", "0589012345", "Sistem Informasi" },
                    { 9, "irfan@kampus.ac.id", "Irfan Maulana, M.Kom.", "0590123456", "Informatika" },
                    { 10, "joko@kampus.ac.id", "Dr. Joko Santoso", "0601234567", "Teknik Informatika" },
                    { 11, "kurniawan@kampus.ac.id", "Kurniawan Adi, M.Sc.", "0612345678", "Sistem Informasi" },
                    { 12, "lestari.i@kampus.ac.id", "Dr. Lestari Indah", "0623456789", "Informatika" },
                    { 13, "made@kampus.ac.id", "Made Wira, M.Kom.", "0634567890", "Teknik Informatika" },
                    { 14, "nia@kampus.ac.id", "Dr. Nia Rahmawati", "0645678901", "Sistem Informasi" },
                    { 15, "oscar@kampus.ac.id", "Oscar Nugraha, M.T.", "0656789012", "Informatika" }
                });

            migrationBuilder.InsertData(
                table: "Mahasiswas",
                columns: new[] { "MahasiswaId", "Angkatan", "DosenId", "Email", "NamaMahasiswa", "Nim" },
                values: new object[,]
                {
                    { 1, 2023, 1, "budi@student.kampus.ac.id", "Budi Santoso", "72230001" },
                    { 2, 2023, 1, "dewi@student.kampus.ac.id", "Dewi Anggraini", "72230002" },
                    { 3, 2023, 2, "eko@student.kampus.ac.id", "Eko Prasetyo", "72230003" },
                    { 4, 2023, 2, "fitri@student.kampus.ac.id", "Fitri Handayani", "72230004" },
                    { 5, 2023, 3, "gilang@student.kampus.ac.id", "Gilang Ramadhan", "72230005" },
                    { 6, 2024, 3, "hana@student.kampus.ac.id", "Hana Kusuma", "72240006" },
                    { 7, 2024, 4, "irfan@student.kampus.ac.id", "Irfan Maulana", "72240007" },
                    { 8, 2024, 4, "joko@student.kampus.ac.id", "Joko Santoso", "72240008" },
                    { 9, 2024, 5, "kurniawan@student.kampus.ac.id", "Kurniawan Adi", "72240009" },
                    { 10, 2025, 5, "lestari@student.kampus.ac.id", "Lestari Indah", "72250010" },
                    { 11, 2025, 6, "made@student.kampus.ac.id", "Made Wira", "72250011" },
                    { 12, 2025, 6, "nia@student.kampus.ac.id", "Nia Rahmawati", "72250012" },
                    { 13, 2026, 7, "oscar@student.kampus.ac.id", "Oscar Nugraha", "72260013" },
                    { 14, 2026, 7, "putri@student.kampus.ac.id", "Putri Ayu Lestari", "72260014" },
                    { 15, 2026, 8, "rizky@student.kampus.ac.id", "Rizky Pratama", "72260015" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dosens_Nidn",
                table: "Dosens",
                column: "Nidn",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Mahasiswas_DosenId",
                table: "Mahasiswas",
                column: "DosenId");

            migrationBuilder.CreateIndex(
                name: "IX_Mahasiswas_Nim",
                table: "Mahasiswas",
                column: "Nim",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Mahasiswas");

            migrationBuilder.DropTable(
                name: "Dosens");
        }
    }
}
