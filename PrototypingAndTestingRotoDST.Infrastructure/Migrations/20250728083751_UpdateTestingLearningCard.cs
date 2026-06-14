using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTestingLearningCard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LearningCardName",
                table: "TestingLearningCards");

            migrationBuilder.RenameColumn(
                name: "TestCardName",
                table: "TestingLearningCards",
                newName: "CardName");

            migrationBuilder.AddColumn<bool>(
                name: "IsPrototypeRequired",
                table: "TestingLearningCards",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "PlannedBuildTime",
                table: "TestingLearningCards",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PlannedDecisionDate",
                table: "TestingLearningCards",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrototypeDescription",
                table: "TestingLearningCards",
                type: "nvarchar(max)",
                nullable: true);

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
                principalColumn: "Id");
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
                name: "IsPrototypeRequired",
                table: "TestingLearningCards");

            migrationBuilder.DropColumn(
                name: "PlannedBuildTime",
                table: "TestingLearningCards");

            migrationBuilder.DropColumn(
                name: "PlannedDecisionDate",
                table: "TestingLearningCards");

            migrationBuilder.DropColumn(
                name: "PrototypeDescription",
                table: "TestingLearningCards");

            migrationBuilder.DropColumn(
                name: "PrototypeOrderId",
                table: "TestingLearningCards");

            migrationBuilder.RenameColumn(
                name: "CardName",
                table: "TestingLearningCards",
                newName: "TestCardName");

            migrationBuilder.AddColumn<string>(
                name: "LearningCardName",
                table: "TestingLearningCards",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }
    }
}
