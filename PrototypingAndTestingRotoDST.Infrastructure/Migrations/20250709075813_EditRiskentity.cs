using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EditRiskentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Rpn",
                table: "Risks",
                newName: "TargetRpn");

            migrationBuilder.AddColumn<int>(
                name: "CurrentRpn",
                table: "Risks",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RiskName",
                table: "Risks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentRpn",
                table: "Risks");

            migrationBuilder.DropColumn(
                name: "RiskName",
                table: "Risks");

            migrationBuilder.RenameColumn(
                name: "TargetRpn",
                table: "Risks",
                newName: "Rpn");
        }
    }
}
