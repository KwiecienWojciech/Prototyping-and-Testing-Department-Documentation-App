using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProtypeOrderEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PrototypeOrders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PrototypeDescription = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    prototypeType = table.Column<int>(type: "int", nullable: false),
                    EstimatedPrototypeCost = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CostCenter = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PrototypeApprovalPerson = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AmountOfPrototypes = table.Column<int>(type: "int", nullable: true),
                    DesiredPrototypeDeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResposibleContactPerson = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SpecialStorageConditions = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ManufacturingInsruction = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    MaterialSpecification = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AssemblyInstruction = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AdditionalInfo = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrototypeOrders", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrototypeOrders");
        }
    }
}
