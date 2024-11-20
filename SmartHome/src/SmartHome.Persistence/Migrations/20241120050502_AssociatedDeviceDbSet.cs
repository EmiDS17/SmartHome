using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHome.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AssociatedDeviceDbSet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssociatedDevice_Devices_DeviceId",
                table: "AssociatedDevice");

            migrationBuilder.DropForeignKey(
                name: "FK_AssociatedDevice_Homes_HomeId",
                table: "AssociatedDevice");

            migrationBuilder.DropForeignKey(
                name: "FK_AssociatedDevice_Rooms_RoomName_RoomHomeId",
                table: "AssociatedDevice");

            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_AssociatedDevice_DeviceHardwareId",
                table: "Notifications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AssociatedDevice",
                table: "AssociatedDevice");

            migrationBuilder.RenameTable(
                name: "AssociatedDevice",
                newName: "AssociatedDevices");

            migrationBuilder.RenameIndex(
                name: "IX_AssociatedDevice_RoomName_RoomHomeId",
                table: "AssociatedDevices",
                newName: "IX_AssociatedDevices_RoomName_RoomHomeId");

            migrationBuilder.RenameIndex(
                name: "IX_AssociatedDevice_HomeId",
                table: "AssociatedDevices",
                newName: "IX_AssociatedDevices_HomeId");

            migrationBuilder.RenameIndex(
                name: "IX_AssociatedDevice_DeviceId",
                table: "AssociatedDevices",
                newName: "IX_AssociatedDevices_DeviceId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssociatedDevices",
                table: "AssociatedDevices",
                column: "HardwareId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssociatedDevices_Devices_DeviceId",
                table: "AssociatedDevices",
                column: "DeviceId",
                principalTable: "Devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AssociatedDevices_Homes_HomeId",
                table: "AssociatedDevices",
                column: "HomeId",
                principalTable: "Homes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AssociatedDevices_Rooms_RoomName_RoomHomeId",
                table: "AssociatedDevices",
                columns: new[] { "RoomName", "RoomHomeId" },
                principalTable: "Rooms",
                principalColumns: new[] { "Name", "HomeId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_AssociatedDevices_DeviceHardwareId",
                table: "Notifications",
                column: "DeviceHardwareId",
                principalTable: "AssociatedDevices",
                principalColumn: "HardwareId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssociatedDevices_Devices_DeviceId",
                table: "AssociatedDevices");

            migrationBuilder.DropForeignKey(
                name: "FK_AssociatedDevices_Homes_HomeId",
                table: "AssociatedDevices");

            migrationBuilder.DropForeignKey(
                name: "FK_AssociatedDevices_Rooms_RoomName_RoomHomeId",
                table: "AssociatedDevices");

            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_AssociatedDevices_DeviceHardwareId",
                table: "Notifications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AssociatedDevices",
                table: "AssociatedDevices");

            migrationBuilder.RenameTable(
                name: "AssociatedDevices",
                newName: "AssociatedDevice");

            migrationBuilder.RenameIndex(
                name: "IX_AssociatedDevices_RoomName_RoomHomeId",
                table: "AssociatedDevice",
                newName: "IX_AssociatedDevice_RoomName_RoomHomeId");

            migrationBuilder.RenameIndex(
                name: "IX_AssociatedDevices_HomeId",
                table: "AssociatedDevice",
                newName: "IX_AssociatedDevice_HomeId");

            migrationBuilder.RenameIndex(
                name: "IX_AssociatedDevices_DeviceId",
                table: "AssociatedDevice",
                newName: "IX_AssociatedDevice_DeviceId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssociatedDevice",
                table: "AssociatedDevice",
                column: "HardwareId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssociatedDevice_Devices_DeviceId",
                table: "AssociatedDevice",
                column: "DeviceId",
                principalTable: "Devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AssociatedDevice_Homes_HomeId",
                table: "AssociatedDevice",
                column: "HomeId",
                principalTable: "Homes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AssociatedDevice_Rooms_RoomName_RoomHomeId",
                table: "AssociatedDevice",
                columns: new[] { "RoomName", "RoomHomeId" },
                principalTable: "Rooms",
                principalColumns: new[] { "Name", "HomeId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_AssociatedDevice_DeviceHardwareId",
                table: "Notifications",
                column: "DeviceHardwareId",
                principalTable: "AssociatedDevice",
                principalColumn: "HardwareId");
        }
    }
}
