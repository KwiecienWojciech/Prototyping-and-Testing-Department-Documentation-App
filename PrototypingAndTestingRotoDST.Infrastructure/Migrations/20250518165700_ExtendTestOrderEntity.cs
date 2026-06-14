using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ExtendTestOrderEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CostCenter",
                table: "TestOrders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EstimatedEndDate",
                table: "TestOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EstimatedResources",
                table: "TestOrders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GoodPartCondition",
                table: "TestOrders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InspectionCharacteristic",
                table: "TestOrders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Method",
                table: "TestOrders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProjectId",
                table: "TestOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ResponsiblePersonId",
                table: "TestOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Target",
                table: "TestOrders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TestObject",
                table: "TestOrders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UsedResources",
                table: "TestOrders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhatAboutMaterial",
                table: "TestOrders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Why",
                table: "TestOrders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TestOrderId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_TestOrders_TestOrderId",
                        column: x => x.TestOrderId,
                        principalTable: "TestOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ResponsiblePeople",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResponsiblePeople", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TestOrders_ProjectId",
                table: "TestOrders",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TestOrders_ResponsiblePersonId",
                table: "TestOrders",
                column: "ResponsiblePersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_TestOrderId",
                table: "Comments",
                column: "TestOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestOrders_Projects_ProjectId",
                table: "TestOrders",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TestOrders_ResponsiblePeople_ResponsiblePersonId",
                table: "TestOrders",
                column: "ResponsiblePersonId",
                principalTable: "ResponsiblePeople",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestOrders_Projects_ProjectId",
                table: "TestOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_TestOrders_ResponsiblePeople_ResponsiblePersonId",
                table: "TestOrders");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Projects");

            migrationBuilder.DropTable(
                name: "ResponsiblePeople");

            migrationBuilder.DropIndex(
                name: "IX_TestOrders_ProjectId",
                table: "TestOrders");

            migrationBuilder.DropIndex(
                name: "IX_TestOrders_ResponsiblePersonId",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "CostCenter",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "EstimatedEndDate",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "EstimatedResources",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "GoodPartCondition",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "InspectionCharacteristic",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "Method",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "ResponsiblePersonId",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "Target",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "TestObject",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "UsedResources",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "WhatAboutMaterial",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "Why",
                table: "TestOrders");
        }
    }
}
