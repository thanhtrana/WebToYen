using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebToYen.Migrations
{
    /// <inheritdoc />
    public partial class AddProductToOrderDraftItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_OrderDraftItems_ProductId",
                table: "OrderDraftItems",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDraftItems_Products_ProductId",
                table: "OrderDraftItems",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "ProductId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderDraftItems_Products_ProductId",
                table: "OrderDraftItems");

            migrationBuilder.DropIndex(
                name: "IX_OrderDraftItems_ProductId",
                table: "OrderDraftItems");
        }
    }
}
