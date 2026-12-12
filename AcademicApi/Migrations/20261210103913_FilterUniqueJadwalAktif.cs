using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademicApi.Migrations
{
    /// <inheritdoc />
    public partial class FilterUniqueJadwalAktif : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_Konsultasi_Jadwal",
                table: "Konsultasis");

            migrationBuilder.CreateIndex(
                name: "UX_Konsultasi_Jadwal_Actif",
                table: "Konsultasis",
                column: "JadwalKonsultasiId",
                unique: true,
                filter: "\"StatusKonsultasi\" IN ('Diajukan', 'Disetujui')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_Konsultasi_Jadwal_Actif",
                table: "Konsultasis");

            migrationBuilder.CreateIndex(
                name: "UX_Konsultasi_Jadwal",
                table: "Konsultasis",
                column: "JadwalKonsultasiId",
                unique: true);
        }
    }
}
