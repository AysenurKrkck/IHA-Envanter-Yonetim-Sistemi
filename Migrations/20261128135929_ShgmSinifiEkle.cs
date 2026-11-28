using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IhaEnvanterSistemi.Migrations
{
    /// <inheritdoc />
    public partial class ShgmSinifiEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ShgmSinifi",
                table: "Dronelar",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShgmSinifi",
                table: "Dronelar");
        }
    }
}
