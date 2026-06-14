using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Fixing2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TestingLearningCards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CardCreator = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TestCardName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TestCardHypothesis = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TestCardTest = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TestCardMetric = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TestCardCriteria = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LearningCardName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LearningCardHypothesis = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LearningCardObservation = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LearningCardLearning = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LearningCardDecision = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TestOrderId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestingLearningCards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestingLearningCards_TestOrders_TestOrderId",
                        column: x => x.TestOrderId,
                        principalTable: "TestOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TestingLearningCards_TestOrderId",
                table: "TestingLearningCards",
                column: "TestOrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TestingLearningCards");
        }
    }
}
