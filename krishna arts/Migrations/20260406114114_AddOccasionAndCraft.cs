using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace krishna_arts.Migrations
{
    /// <inheritdoc />
    public partial class AddOccasionAndCraft : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Craft",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Occasion",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Craft",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Occasion",
                table: "Products");
        }
    }
}
