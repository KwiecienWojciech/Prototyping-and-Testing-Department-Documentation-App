using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DeleteRelationBetweenValidationAndPrototypeOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestOrders_PrototypeOrders_PrototypeOrderId",
                table: "TestOrders");

            migrationBuilder.DropIndex(
                name: "IX_TestOrders_PrototypeOrderId",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "PrototypeOrderId",
                table: "TestOrders");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PrototypeOrderId",
                table: "TestOrders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestOrders_PrototypeOrderId",
                table: "TestOrders",
                column: "PrototypeOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestOrders_PrototypeOrders_PrototypeOrderId",
                table: "TestOrders",
                column: "PrototypeOrderId",
                principalTable: "PrototypeOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
