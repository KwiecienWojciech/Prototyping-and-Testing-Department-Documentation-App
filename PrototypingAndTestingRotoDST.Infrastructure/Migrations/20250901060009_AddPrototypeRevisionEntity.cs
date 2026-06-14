using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPrototypeRevisionEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PrototypeRevisions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    PrototypeOrderId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrototypeRevisions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrototypeRevisions_PrototypeOrders_PrototypeOrderId",
                        column: x => x.PrototypeOrderId,
                        principalTable: "PrototypeOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrototypeRevisions_PrototypeOrderId_Name",
                table: "PrototypeRevisions",
                columns: new[] { "PrototypeOrderId", "Name" },
                unique: true,
                filter: "[Name] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrototypeRevisions");
        }
    }
}
