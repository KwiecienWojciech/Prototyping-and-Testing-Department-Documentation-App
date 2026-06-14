using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedTestOrderResposiblePersonEnittytoLocalSql : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestOrderResponsiblePerson_ResponsiblePeople_ResponsiblePersonId",
                table: "TestOrderResponsiblePerson");

            migrationBuilder.DropForeignKey(
                name: "FK_TestOrderResponsiblePerson_TestOrders_TestOrderId",
                table: "TestOrderResponsiblePerson");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TestOrderResponsiblePerson",
                table: "TestOrderResponsiblePerson");

            migrationBuilder.RenameTable(
                name: "TestOrderResponsiblePerson",
                newName: "TestOrderResponsiblePeople");

            migrationBuilder.RenameIndex(
                name: "IX_TestOrderResponsiblePerson_ResponsiblePersonId",
                table: "TestOrderResponsiblePeople",
                newName: "IX_TestOrderResponsiblePeople_ResponsiblePersonId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TestOrderResponsiblePeople",
                table: "TestOrderResponsiblePeople",
                columns: new[] { "TestOrderId", "ResponsiblePersonId" });

            migrationBuilder.AddForeignKey(
                name: "FK_TestOrderResponsiblePeople_ResponsiblePeople_ResponsiblePersonId",
                table: "TestOrderResponsiblePeople",
                column: "ResponsiblePersonId",
                principalTable: "ResponsiblePeople",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TestOrderResponsiblePeople_TestOrders_TestOrderId",
                table: "TestOrderResponsiblePeople",
                column: "TestOrderId",
                principalTable: "TestOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestOrderResponsiblePeople_ResponsiblePeople_ResponsiblePersonId",
                table: "TestOrderResponsiblePeople");

            migrationBuilder.DropForeignKey(
                name: "FK_TestOrderResponsiblePeople_TestOrders_TestOrderId",
                table: "TestOrderResponsiblePeople");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TestOrderResponsiblePeople",
                table: "TestOrderResponsiblePeople");

            migrationBuilder.RenameTable(
                name: "TestOrderResponsiblePeople",
                newName: "TestOrderResponsiblePerson");

            migrationBuilder.RenameIndex(
                name: "IX_TestOrderResponsiblePeople_ResponsiblePersonId",
                table: "TestOrderResponsiblePerson",
                newName: "IX_TestOrderResponsiblePerson_ResponsiblePersonId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TestOrderResponsiblePerson",
                table: "TestOrderResponsiblePerson",
                columns: new[] { "TestOrderId", "ResponsiblePersonId" });

            migrationBuilder.AddForeignKey(
                name: "FK_TestOrderResponsiblePerson_ResponsiblePeople_ResponsiblePersonId",
                table: "TestOrderResponsiblePerson",
                column: "ResponsiblePersonId",
                principalTable: "ResponsiblePeople",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TestOrderResponsiblePerson_TestOrders_TestOrderId",
                table: "TestOrderResponsiblePerson",
                column: "TestOrderId",
                principalTable: "TestOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
