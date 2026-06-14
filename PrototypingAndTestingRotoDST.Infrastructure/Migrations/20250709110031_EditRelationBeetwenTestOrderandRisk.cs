using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EditRelationBeetwenTestOrderandRisk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TestOrderRisks");

            migrationBuilder.AddColumn<int>(
                name: "TestOrderId",
                table: "Risks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Risks_TestOrderId",
                table: "Risks",
                column: "TestOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Risks_TestOrders_TestOrderId",
                table: "Risks",
                column: "TestOrderId",
                principalTable: "TestOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Risks_TestOrders_TestOrderId",
                table: "Risks");

            migrationBuilder.DropIndex(
                name: "IX_Risks_TestOrderId",
                table: "Risks");

            migrationBuilder.DropColumn(
                name: "TestOrderId",
                table: "Risks");

            migrationBuilder.CreateTable(
                name: "TestOrderRisks",
                columns: table => new
                {
                    TestOrderId = table.Column<int>(type: "int", nullable: false),
                    RiskId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestOrderRisks", x => new { x.TestOrderId, x.RiskId });
                    table.ForeignKey(
                        name: "FK_TestOrderRisks_Risks_RiskId",
                        column: x => x.RiskId,
                        principalTable: "Risks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TestOrderRisks_TestOrders_TestOrderId",
                        column: x => x.TestOrderId,
                        principalTable: "TestOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TestOrderRisks_RiskId",
                table: "TestOrderRisks",
                column: "RiskId");
        }
    }
}
