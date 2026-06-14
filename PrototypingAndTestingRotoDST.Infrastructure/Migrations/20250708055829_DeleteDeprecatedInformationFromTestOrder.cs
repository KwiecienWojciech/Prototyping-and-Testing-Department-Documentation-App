using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DeleteDeprecatedInformationFromTestOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EstimatedResources",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "InspectionCharacteristic",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "Links",
                table: "TestOrders");

            migrationBuilder.DropColumn(
                name: "Method",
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

            migrationBuilder.RenameColumn(
                name: "ResponsiblePersonId",
                table: "TestOrders",
                newName: "ValidationEnvironment");

            migrationBuilder.RenameColumn(
                name: "GoodPartCondition",
                table: "TestOrders",
                newName: "TestMethod");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "TestOrders",
                type: "nvarchar(max)",
                nullable: true);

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
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "TestOrders");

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

            migrationBuilder.RenameColumn(
                name: "ValidationEnvironment",
                table: "TestOrders",
                newName: "ResponsiblePersonId");

            migrationBuilder.RenameColumn(
                name: "TestMethod",
                table: "TestOrders",
                newName: "GoodPartCondition");

            migrationBuilder.AddColumn<string>(
                name: "EstimatedResources",
                table: "TestOrders",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InspectionCharacteristic",
                table: "TestOrders",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Links",
                table: "TestOrders",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Method",
                table: "TestOrders",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Target",
                table: "TestOrders",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TestObject",
                table: "TestOrders",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UsedResources",
                table: "TestOrders",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhatAboutMaterial",
                table: "TestOrders",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Why",
                table: "TestOrders",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
