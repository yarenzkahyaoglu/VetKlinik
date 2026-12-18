using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetKlinik.Data.Migrations
{
    /// <inheritdoc />
    public partial class HayvanKunye : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "KunyeIletisim",
                table: "EvcilHayvanlar",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KunyeKodu",
                table: "EvcilHayvanlar",
                type: "TEXT",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KunyeNotu",
                table: "EvcilHayvanlar",
                type: "TEXT",
                maxLength: 300,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EvcilHayvanlar_KunyeKodu",
                table: "EvcilHayvanlar",
                column: "KunyeKodu",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EvcilHayvanlar_KunyeKodu",
                table: "EvcilHayvanlar");

            migrationBuilder.DropColumn(
                name: "KunyeIletisim",
                table: "EvcilHayvanlar");

            migrationBuilder.DropColumn(
                name: "KunyeKodu",
                table: "EvcilHayvanlar");

            migrationBuilder.DropColumn(
                name: "KunyeNotu",
                table: "EvcilHayvanlar");
        }
    }
}
