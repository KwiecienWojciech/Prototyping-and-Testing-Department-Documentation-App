using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EditProtypeOrderEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "prototypeType",
                table: "PrototypeOrders",
                newName: "PrototypeType");

            migrationBuilder.AddColumn<string>(
                name: "CreatorEmail",
                table: "PrototypeOrders",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatorName",
                table: "PrototypeOrders",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatorEmail",
                table: "PrototypeOrders");

            migrationBuilder.DropColumn(
                name: "CreatorName",
                table: "PrototypeOrders");

            migrationBuilder.RenameColumn(
                name: "PrototypeType",
                table: "PrototypeOrders",
                newName: "prototypeType");
        }
    }
}
