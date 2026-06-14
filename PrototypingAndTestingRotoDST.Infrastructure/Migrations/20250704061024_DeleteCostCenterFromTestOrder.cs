using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DeleteCostCenterFromTestOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CostCenter",
                table: "TestOrders");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CostCenter",
                table: "TestOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }
    }
}
