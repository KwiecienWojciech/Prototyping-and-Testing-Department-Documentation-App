using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DeletePrototypeProperitesFromTestOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TestOrderResponsiblePeople");

            migrationBuilder.DropColumn(
                name: "IsPrototypeRequired",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "PlannedBuildTime",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "PlannedDecisionDate",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "PrototypeDescription",
                table: "TestOrders");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPrototypeRequired",
                table: "TestOrders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "PlannedBuildTime",
                table: "TestOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PlannedDecisionDate",
                table: "TestOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrototypeDescription",
                table: "TestOrders",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TestOrderResponsiblePeople",
                columns: table => new
                {
                    TestOrderId = table.Column<int>(type: "int", nullable: false),
                    ResponsiblePersonId = table.Column<int>(type: "int", nullable: false)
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
    }
}
