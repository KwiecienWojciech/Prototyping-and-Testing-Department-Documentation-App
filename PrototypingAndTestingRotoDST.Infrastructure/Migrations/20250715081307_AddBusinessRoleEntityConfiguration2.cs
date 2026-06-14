using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrototypingAndTestingRotoDST.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBusinessRoleEntityConfiguration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BusinessRole",
                table: "AspNetUsers");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_BusinessRoleId",
                table: "AspNetUsers",
                column: "BusinessRoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_BusinessRoles_BusinessRoleId",
                table: "AspNetUsers",
                column: "BusinessRoleId",
                principalTable: "BusinessRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_BusinessRoles_BusinessRoleId",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_BusinessRoleId",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "BusinessRole",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
