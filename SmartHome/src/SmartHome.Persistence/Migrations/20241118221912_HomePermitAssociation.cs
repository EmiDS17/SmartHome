using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHome.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class HomePermitAssociation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HomePermits_AssociatedHomes_AssociatedHomeUserId_AssociatedHomeHomeId",
                table: "HomePermits");

            migrationBuilder.DropIndex(
                name: "IX_HomePermits_AssociatedHomeUserId_AssociatedHomeHomeId",
                table: "HomePermits");

            migrationBuilder.DropColumn(
                name: "AssociatedHomeHomeId",
                table: "HomePermits");

            migrationBuilder.DropColumn(
                name: "AssociatedHomeUserId",
                table: "HomePermits");

            migrationBuilder.CreateTable(
                name: "HomePermitAssociation",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HomeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HomePermitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomePermitAssociation", x => new { x.UserId, x.HomeId, x.HomePermitId });
                    table.ForeignKey(
                        name: "FK_HomePermitAssociation_AssociatedHomes_UserId_HomeId",
                        columns: x => new { x.UserId, x.HomeId },
                        principalTable: "AssociatedHomes",
                        principalColumns: new[] { "UserId", "HomeId" });
                    table.ForeignKey(
                        name: "FK_HomePermitAssociation_HomePermits_HomePermitId",
                        column: x => x.HomePermitId,
                        principalTable: "HomePermits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HomePermitAssociation_HomePermitId",
                table: "HomePermitAssociation",
                column: "HomePermitId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HomePermitAssociation");

            migrationBuilder.AddColumn<Guid>(
                name: "AssociatedHomeHomeId",
                table: "HomePermits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AssociatedHomeUserId",
                table: "HomePermits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "HomePermits",
                keyColumn: "Id",
                keyValue: new Guid("3410b141-f8f2-494f-b596-ba4dc8e3de10"),
                columns: new[] { "AssociatedHomeHomeId", "AssociatedHomeUserId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "HomePermits",
                keyColumn: "Id",
                keyValue: new Guid("3aed758a-a421-40a0-8d99-58b6abb385a5"),
                columns: new[] { "AssociatedHomeHomeId", "AssociatedHomeUserId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "HomePermits",
                keyColumn: "Id",
                keyValue: new Guid("58be7da9-316c-4c05-97b4-c39b84b3d245"),
                columns: new[] { "AssociatedHomeHomeId", "AssociatedHomeUserId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "HomePermits",
                keyColumn: "Id",
                keyValue: new Guid("6e2a6110-046a-405b-8a34-70c6542a29fe"),
                columns: new[] { "AssociatedHomeHomeId", "AssociatedHomeUserId" },
                values: new object[] { null, null });

            migrationBuilder.CreateIndex(
                name: "IX_HomePermits_AssociatedHomeUserId_AssociatedHomeHomeId",
                table: "HomePermits",
                columns: new[] { "AssociatedHomeUserId", "AssociatedHomeHomeId" });

            migrationBuilder.AddForeignKey(
                name: "FK_HomePermits_AssociatedHomes_AssociatedHomeUserId_AssociatedHomeHomeId",
                table: "HomePermits",
                columns: new[] { "AssociatedHomeUserId", "AssociatedHomeHomeId" },
                principalTable: "AssociatedHomes",
                principalColumns: new[] { "UserId", "HomeId" });
        }
    }
}
