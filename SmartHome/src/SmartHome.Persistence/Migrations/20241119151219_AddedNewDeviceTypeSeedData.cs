using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartHome.Persistence.Migrations;

/// <inheritdoc />
public partial class AddedNewDeviceTypeSeedData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "DeviceTypes",
            keyColumn: "Id",
            keyValue: new Guid("8ba9f38b-93d8-4abd-a9e6-021b4eab33e2"),
            column: "Type",
            value: "WindowSensor");

        migrationBuilder.InsertData(
            table: "DeviceTypes",
            columns: new[] { "Id", "Type" },
            values: new object[,]
            {
                { new Guid("4618e3de-9acd-42b5-96d7-83ef7ce37fbf"), "MovementSensor" },
                { new Guid("bf03b7c9-bbce-4970-aae3-078918d44b8e"), "Lamp" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "DeviceTypes",
            keyColumn: "Id",
            keyValue: new Guid("4618e3de-9acd-42b5-96d7-83ef7ce37fbf"));

        migrationBuilder.DeleteData(
            table: "DeviceTypes",
            keyColumn: "Id",
            keyValue: new Guid("bf03b7c9-bbce-4970-aae3-078918d44b8e"));

        migrationBuilder.UpdateData(
            table: "DeviceTypes",
            keyColumn: "Id",
            keyValue: new Guid("8ba9f38b-93d8-4abd-a9e6-021b4eab33e2"),
            column: "Type",
            value: "Sensor");
    }
}
