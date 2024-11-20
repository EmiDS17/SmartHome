using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHome.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AssociatedDevicePrimaryKeyChange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_AssociatedDevice_DeviceId_DeviceHomeId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_DeviceId_DeviceHomeId",
                table: "Notifications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AssociatedDevice",
                table: "AssociatedDevice");

            migrationBuilder.DropColumn(
                name: "DeviceHomeId",
                table: "Notifications");

            migrationBuilder.RenameColumn(
                name: "DeviceId",
                table: "Notifications",
                newName: "DeviceHardwareId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssociatedDevice",
                table: "AssociatedDevice",
                column: "HardwareId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_DeviceHardwareId",
                table: "Notifications",
                column: "DeviceHardwareId");

            migrationBuilder.CreateIndex(
                name: "IX_AssociatedDevice_DeviceId",
                table: "AssociatedDevice",
                column: "DeviceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_AssociatedDevice_DeviceHardwareId",
                table: "Notifications",
                column: "DeviceHardwareId",
                principalTable: "AssociatedDevice",
                principalColumn: "HardwareId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_AssociatedDevice_DeviceHardwareId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_DeviceHardwareId",
                table: "Notifications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AssociatedDevice",
                table: "AssociatedDevice");

            migrationBuilder.DropIndex(
                name: "IX_AssociatedDevice_DeviceId",
                table: "AssociatedDevice");

            migrationBuilder.RenameColumn(
                name: "DeviceHardwareId",
                table: "Notifications",
                newName: "DeviceId");

            migrationBuilder.AddColumn<Guid>(
                name: "DeviceHomeId",
                table: "Notifications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssociatedDevice",
                table: "AssociatedDevice",
                columns: new[] { "DeviceId", "HomeId" });

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_DeviceId_DeviceHomeId",
                table: "Notifications",
                columns: new[] { "DeviceId", "DeviceHomeId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_AssociatedDevice_DeviceId_DeviceHomeId",
                table: "Notifications",
                columns: new[] { "DeviceId", "DeviceHomeId" },
                principalTable: "AssociatedDevice",
                principalColumns: new[] { "DeviceId", "HomeId" });
        }
    }
}
