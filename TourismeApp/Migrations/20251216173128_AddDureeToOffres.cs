using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TourismeApp.Migrations
{
    public partial class AddDureeToOffres : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Duree",
                table: "Offres",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Duree",
                table: "Offres");
        }
    }
}
