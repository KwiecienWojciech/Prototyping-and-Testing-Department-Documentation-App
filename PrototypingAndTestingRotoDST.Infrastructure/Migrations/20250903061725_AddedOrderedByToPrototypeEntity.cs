using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedOrderedByToPrototypeEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestingLearningCards_PrototypeOrders_PrototypeOrderId",
                table: "TestingLearningCards");

            migrationBuilder.DropColumn(
                name: "AmountOfPrototypes",
                table: "PrototypeOrders");

            migrationBuilder.DropColumn(
                name: "AssemblyInstruction",
                table: "PrototypeOrders");

            migrationBuilder.DropColumn(
                name: "CostCenter",
                table: "PrototypeOrders");

            migrationBuilder.DropColumn(
                name: "DesiredPrototypeDeliveryDate",
                table: "PrototypeOrders");

            migrationBuilder.DropColumn(
                name: "EstimatedPrototypeCost",
                table: "PrototypeOrders");

            migrationBuilder.DropColumn(
                name: "ManufacturingInsruction",
                table: "PrototypeOrders");

            migrationBuilder.DropColumn(
                name: "MaterialSpecification",
                table: "PrototypeOrders");

            migrationBuilder.DropColumn(
                name: "PrototypeApprovalPerson",
                table: "PrototypeOrders");

            migrationBuilder.DropColumn(
                name: "ResposibleContactPerson",
                table: "PrototypeOrders");

            migrationBuilder.DropColumn(
                name: "SpecialStorageConditions",
                table: "PrototypeOrders");

            migrationBuilder.AlterColumn<string>(
                name: "AdditionalInfo",
                table: "PrototypeOrders",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderedBy",
                table: "PrototypeOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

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

            migrationBuilder.DropColumn(
                name: "OrderedBy",
                table: "PrototypeOrders");

            migrationBuilder.AlterColumn<string>(
                name: "AdditionalInfo",
                table: "PrototypeOrders",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AmountOfPrototypes",
                table: "PrototypeOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssemblyInstruction",
                table: "PrototypeOrders",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CostCenter",
                table: "PrototypeOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DesiredPrototypeDeliveryDate",
                table: "PrototypeOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EstimatedPrototypeCost",
                table: "PrototypeOrders",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManufacturingInsruction",
                table: "PrototypeOrders",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaterialSpecification",
                table: "PrototypeOrders",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrototypeApprovalPerson",
                table: "PrototypeOrders",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResposibleContactPerson",
                table: "PrototypeOrders",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialStorageConditions",
                table: "PrototypeOrders",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TestingLearningCards_PrototypeOrders_PrototypeOrderId",
                table: "TestingLearningCards",
                column: "PrototypeOrderId",
                principalTable: "PrototypeOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
