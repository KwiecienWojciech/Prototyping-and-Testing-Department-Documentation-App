using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CreateRealtionbetweenTestingCardAndPrototypeOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PrototypeOrderId",
                table: "TestingLearningCards",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestingLearningCards_PrototypeOrderId",
                table: "TestingLearningCards",
                column: "PrototypeOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestingLearningCards_PrototypeOrders_PrototypeOrderId",
                table: "TestingLearningCards",
                column: "PrototypeOrderId",
                principalTable: "PrototypeOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestingLearningCards_PrototypeOrders_PrototypeOrderId",
                table: "TestingLearningCards");

            migrationBuilder.DropIndex(
                name: "IX_TestingLearningCards_PrototypeOrderId",
                table: "TestingLearningCards");

            migrationBuilder.DropColumn(
                name: "PrototypeOrderId",
                table: "TestingLearningCards");
        }
    }
}
