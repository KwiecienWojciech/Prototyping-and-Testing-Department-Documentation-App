using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedAttachmentsEntitiesToAllProotypeORderTabs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ManufacturingAttachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BlobUri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PrototypeOrderId = table.Column<int>(type: "int", nullable: false),
                    UploadedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManufacturingAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ManufacturingAttachments_PrototypeOrders_PrototypeOrderId",
                        column: x => x.PrototypeOrderId,
                        principalTable: "PrototypeOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProcessQualityAttachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BlobUri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PrototypeOrderId = table.Column<int>(type: "int", nullable: false),
                    UploadedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessQualityAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcessQualityAttachments_PrototypeOrders_PrototypeOrderId",
                        column: x => x.PrototypeOrderId,
                        principalTable: "PrototypeOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductQualityAttachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BlobUri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PrototypeOrderId = table.Column<int>(type: "int", nullable: false),
                    UploadedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductQualityAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductQualityAttachments_PrototypeOrders_PrototypeOrderId",
                        column: x => x.PrototypeOrderId,
                        principalTable: "PrototypeOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TestingCenterAttachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BlobUri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PrototypeOrderId = table.Column<int>(type: "int", nullable: false),
                    UploadedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestingCenterAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestingCenterAttachments_PrototypeOrders_PrototypeOrderId",
                        column: x => x.PrototypeOrderId,
                        principalTable: "PrototypeOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingAttachments_PrototypeOrderId",
                table: "ManufacturingAttachments",
                column: "PrototypeOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessQualityAttachments_PrototypeOrderId",
                table: "ProcessQualityAttachments",
                column: "PrototypeOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductQualityAttachments_PrototypeOrderId",
                table: "ProductQualityAttachments",
                column: "PrototypeOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_TestingCenterAttachments_PrototypeOrderId",
                table: "TestingCenterAttachments",
                column: "PrototypeOrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ManufacturingAttachments");

            migrationBuilder.DropTable(
                name: "ProcessQualityAttachments");

            migrationBuilder.DropTable(
                name: "ProductQualityAttachments");

            migrationBuilder.DropTable(
                name: "TestingCenterAttachments");
        }
    }
}
