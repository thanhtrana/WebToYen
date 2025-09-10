using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebToYen.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMomoInfoFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MomoInfos_Orders_OrderId1",
                table: "MomoInfos");

            migrationBuilder.DropIndex(
                name: "IX_MomoInfos_OrderId1",
                table: "MomoInfos");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "MomoInfos");

            migrationBuilder.DropColumn(
                name: "OrderId1",
                table: "MomoInfos");

            migrationBuilder.AlterColumn<int>(
                name: "OrderRefId",
                table: "MomoInfos",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_MomoInfos_OrderRefId",
                table: "MomoInfos",
                column: "OrderRefId");

            migrationBuilder.AddForeignKey(
                name: "FK_MomoInfos_Orders_OrderRefId",
                table: "MomoInfos",
                column: "OrderRefId",
                principalTable: "Orders",
                principalColumn: "OrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MomoInfos_Orders_OrderRefId",
                table: "MomoInfos");

            migrationBuilder.DropIndex(
                name: "IX_MomoInfos_OrderRefId",
                table: "MomoInfos");

            migrationBuilder.AlterColumn<int>(
                name: "OrderRefId",
                table: "MomoInfos",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderId",
                table: "MomoInfos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrderId1",
                table: "MomoInfos",
                type: "int",
                nullable: true);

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
    }
}
