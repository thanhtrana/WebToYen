using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebToYen.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderRefIdMomoinfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrderId1",
                table: "MomoInfos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrderRefId",
                table: "MomoInfos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_MomoInfos_OrderId1",
                table: "MomoInfos",
                column: "OrderId1");

            migrationBuilder.AddForeignKey(
                name: "FK_MomoInfos_Orders_OrderId1",
                table: "MomoInfos",
                column: "OrderId1",
                principalTable: "Orders",
                principalColumn: "OrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MomoInfos_Orders_OrderId1",
                table: "MomoInfos");

            migrationBuilder.DropIndex(
                name: "IX_MomoInfos_OrderId1",
                table: "MomoInfos");

            migrationBuilder.DropColumn(
                name: "OrderId1",
                table: "MomoInfos");

            migrationBuilder.DropColumn(
                name: "OrderRefId",
                table: "MomoInfos");
        }
    }
}
