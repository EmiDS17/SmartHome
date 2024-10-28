using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHome.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Notifications : Migration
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

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HomeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeviceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeviceHomeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NotificationType = table.Column<int>(type: "int", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AssociatedHomeHomeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AssociatedHomeUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_AssociatedDevice_DeviceId_DeviceHomeId",
                        columns: x => new { x.DeviceId, x.DeviceHomeId },
                        principalTable: "AssociatedDevice",
                        principalColumns: new[] { "DeviceId", "HomeId" });
                    table.ForeignKey(
                        name: "FK_Notifications_AssociatedHomes_AssociatedHomeUserId_AssociatedHomeHomeId",
                        columns: x => new { x.AssociatedHomeUserId, x.AssociatedHomeHomeId },
                        principalTable: "AssociatedHomes",
                        principalColumns: new[] { "UserId", "HomeId" });
                    table.ForeignKey(
                        name: "FK_Notifications_Homes_HomeId",
                        column: x => x.HomeId,
                        principalTable: "Homes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_AssociatedHomeUserId_AssociatedHomeHomeId",
                table: "Notifications",
                columns: new[] { "AssociatedHomeUserId", "AssociatedHomeHomeId" });

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_DeviceId_DeviceHomeId",
                table: "Notifications",
                columns: new[] { "DeviceId", "DeviceHomeId" });

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_HomeId",
                table: "Notifications",
                column: "HomeId");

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

            migrationBuilder.DropTable(
                name: "Notifications");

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
}
