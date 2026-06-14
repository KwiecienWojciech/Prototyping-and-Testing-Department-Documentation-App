using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedCostCenterToProjectEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CostCenter",
                table: "Projects",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CostCenter",
                table: "Projects");
        }
    }
}
