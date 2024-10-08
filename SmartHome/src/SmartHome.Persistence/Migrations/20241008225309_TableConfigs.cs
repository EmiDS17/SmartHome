using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHome.Persistence.Migrations;

/// <inheritdoc />
public partial class TableConfigs : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_HomePermit_AssociatedHomes_AssociatedHomeUserId_AssociatedHomeHomeId",
            table: "HomePermit");

        migrationBuilder.DropPrimaryKey(
            name: "PK_HomePermit",
            table: "HomePermit");

        migrationBuilder.RenameTable(
            name: "HomePermit",
            newName: "HomePermits");

        migrationBuilder.RenameIndex(
            name: "IX_HomePermit_AssociatedHomeUserId_AssociatedHomeHomeId",
            table: "HomePermits",
            newName: "IX_HomePermits_AssociatedHomeUserId_AssociatedHomeHomeId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_HomePermits",
            table: "HomePermits",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_HomePermits_AssociatedHomes_AssociatedHomeUserId_AssociatedHomeHomeId",
            table: "HomePermits",
            columns: new[] { "AssociatedHomeUserId", "AssociatedHomeHomeId" },
            principalTable: "AssociatedHomes",
            principalColumns: new[] { "UserId", "HomeId" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_HomePermits_AssociatedHomes_AssociatedHomeUserId_AssociatedHomeHomeId",
            table: "HomePermits");

        migrationBuilder.DropPrimaryKey(
            name: "PK_HomePermits",
            table: "HomePermits");

        migrationBuilder.RenameTable(
            name: "HomePermits",
            newName: "HomePermit");

        migrationBuilder.RenameIndex(
            name: "IX_HomePermits_AssociatedHomeUserId_AssociatedHomeHomeId",
            table: "HomePermit",
            newName: "IX_HomePermit_AssociatedHomeUserId_AssociatedHomeHomeId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_HomePermit",
            table: "HomePermit",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_HomePermit_AssociatedHomes_AssociatedHomeUserId_AssociatedHomeHomeId",
            table: "HomePermit",
            columns: new[] { "AssociatedHomeUserId", "AssociatedHomeHomeId" },
            principalTable: "AssociatedHomes",
            principalColumns: new[] { "UserId", "HomeId" });
    }
}
