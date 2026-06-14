using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EntitiesConfiguratioNAdjustmanet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestingLearningCards_PrototypeOrders_PrototypeOrderId",
                table: "TestingLearningCards");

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

            migrationBuilder.AddForeignKey(
                name: "FK_TestingLearningCards_PrototypeOrders_PrototypeOrderId",
                table: "TestingLearningCards",
                column: "PrototypeOrderId",
                principalTable: "PrototypeOrders",
                principalColumn: "Id");
        }
    }
}
