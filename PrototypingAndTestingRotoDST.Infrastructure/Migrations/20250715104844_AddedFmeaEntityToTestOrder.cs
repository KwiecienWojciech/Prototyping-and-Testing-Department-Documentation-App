using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedFmeaEntityToTestOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Fmeas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TestOrderId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fmeas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Fmeas_TestOrders_TestOrderId",
                        column: x => x.TestOrderId,
                        principalTable: "TestOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TestOrderFmeaAttachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    BlobUri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FmeaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestOrderFmeaAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestOrderFmeaAttachments_Fmeas_FmeaId",
                        column: x => x.FmeaId,
                        principalTable: "Fmeas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TestOrderFmeaLinks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FmeaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestOrderFmeaLinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestOrderFmeaLinks_Fmeas_FmeaId",
                        column: x => x.FmeaId,
                        principalTable: "Fmeas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Fmeas_TestOrderId",
                table: "Fmeas",
                column: "TestOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_TestOrderFmeaAttachments_FmeaId",
                table: "TestOrderFmeaAttachments",
                column: "FmeaId");

            migrationBuilder.CreateIndex(
                name: "IX_TestOrderFmeaLinks_FmeaId",
                table: "TestOrderFmeaLinks",
                column: "FmeaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TestOrderFmeaAttachments");

            migrationBuilder.DropTable(
                name: "TestOrderFmeaLinks");

            migrationBuilder.DropTable(
                name: "Fmeas");
        }
    }
}
