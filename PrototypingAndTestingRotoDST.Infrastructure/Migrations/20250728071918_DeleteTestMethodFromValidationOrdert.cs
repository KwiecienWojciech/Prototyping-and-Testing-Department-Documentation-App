using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DeleteTestMethodFromValidationOrdert : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TestMethod",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "ValidationEnvironment",
                table: "TestOrders");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TestMethod",
                table: "TestOrders",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ValidationEnvironment",
                table: "TestOrders",
                type: "int",
                nullable: true);
        }
    }
}
