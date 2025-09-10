using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebToYen.Migrations
{
    /// <inheritdoc />
    public partial class AddDiscountTypeAndValueToPromotion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DiscountPercent",
                table: "Promotions",
                newName: "DiscountType");

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountValue",
                table: "Promotions",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiscountValue",
                table: "Promotions");

            migrationBuilder.RenameColumn(
                name: "DiscountType",
                table: "Promotions",
                newName: "DiscountPercent");
        }
    }
}
