using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddManyResposiblePeopleToTestOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestOrders_ResponsiblePeople_ResponsiblePersonId",
                table: "TestOrders");

            migrationBuilder.DropIndex(
                name: "IX_TestOrders_ResponsiblePersonId",
                table: "TestOrders");

            migrationBuilder.CreateTable(
                name: "TestOrderResponsiblePeople",
                columns: table => new
                {
                    TestOrderId = table.Column<int>(type: "int", nullable: false),
                    ResponsiblePersonId = table.Column<int>(type: "int", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestOrderResponsiblePeople", x => new { x.TestOrderId, x.ResponsiblePersonId });
                    table.ForeignKey(
                        name: "FK_TestOrderResponsiblePeople_ResponsiblePeople_ResponsiblePersonId",
                        column: x => x.ResponsiblePersonId,
                        principalTable: "ResponsiblePeople",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TestOrderResponsiblePeople_TestOrders_TestOrderId",
                        column: x => x.TestOrderId,
                        principalTable: "TestOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TestOrderResponsiblePeople_ResponsiblePersonId",
                table: "TestOrderResponsiblePeople",
                column: "ResponsiblePersonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TestOrderResponsiblePeople");

            migrationBuilder.CreateIndex(
                name: "IX_TestOrders_ResponsiblePersonId",
                table: "TestOrders",
                column: "ResponsiblePersonId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestOrders_ResponsiblePeople_ResponsiblePersonId",
                table: "TestOrders",
                column: "ResponsiblePersonId",
                principalTable: "ResponsiblePeople",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
