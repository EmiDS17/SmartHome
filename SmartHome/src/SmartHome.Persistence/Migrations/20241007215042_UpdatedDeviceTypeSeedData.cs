using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartHome.Persistence.Migrations;

/// <inheritdoc />
public partial class UpdatedDeviceTypeSeedData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "DeviceTypes",
            keyColumn: "Id",
            keyValue: new Guid("1dba94cd-8f1b-431b-a7c0-e37ff31b0c35"));

        migrationBuilder.DeleteData(
            table: "DeviceTypes",
            keyColumn: "Id",
            keyValue: new Guid("65a47b0a-9d0e-439f-8dca-b3591e2845ce"));

        migrationBuilder.AlterColumn<string>(
            name: "Photo",
            table: "Users",
            type: "nvarchar(max)",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.InsertData(
            table: "DeviceTypes",
            columns: new[] { "Id", "Type" },
            values: new object[,]
            {
                { new Guid("8ba9f38b-93d8-4abd-a9e6-021b4eab33e2"), "Sensor" },
                { new Guid("c54f51e4-9960-44bf-8802-0c796d1ed8d8"), "Camera" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "DeviceTypes",
            keyColumn: "Id",
            keyValue: new Guid("8ba9f38b-93d8-4abd-a9e6-021b4eab33e2"));

        migrationBuilder.DeleteData(
            table: "DeviceTypes",
            keyColumn: "Id",
            keyValue: new Guid("c54f51e4-9960-44bf-8802-0c796d1ed8d8"));

        migrationBuilder.AlterColumn<string>(
            name: "Photo",
            table: "Users",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: string.Empty,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)",
            oldNullable: true);

        migrationBuilder.InsertData(
            table: "DeviceTypes",
            columns: new[] { "Id", "Type" },
            values: new object[,]
            {
                { new Guid("1dba94cd-8f1b-431b-a7c0-e37ff31b0c35"), "Sensor" },
                { new Guid("65a47b0a-9d0e-439f-8dca-b3591e2845ce"), "Camera" }
            });
    }
}
