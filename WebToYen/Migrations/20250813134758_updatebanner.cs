using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebToYen.Migrations
{
    /// <inheritdoc />
    public partial class updatebanner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BannerName",
                table: "Banners",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Banners",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BannerName",
                table: "Banners");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Banners");
        }
    }
}
