using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetKlinik.Data.Migrations
{
    /// <inheritdoc />
    public partial class RandevuPuan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Puan",
                table: "Randevular",
                type: "INTEGER",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Puan",
                table: "Randevular");
        }
    }
}
