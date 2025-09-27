using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebToYen.Migrations
{
    /// <inheritdoc />
    public partial class AddDesContactForm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Service",
                table: "ContactForms",
                newName: "Description");

            migrationBuilder.AddColumn<string>(
                name: "ContactType",
                table: "ContactForms",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsHandled",
                table: "ContactForms",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContactType",
                table: "ContactForms");

            migrationBuilder.DropColumn(
                name: "IsHandled",
                table: "ContactForms");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "ContactForms",
                newName: "Service");
        }
    }
}
