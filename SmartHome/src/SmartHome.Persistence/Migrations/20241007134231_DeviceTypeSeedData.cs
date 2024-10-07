using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartHome.Persistence.Migrations;

/// <inheritdoc />
public partial class DeviceTypeSeedData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "DeviceTypes",
            columns: new[] { "Id", "Type" },
            values: new object[,]
            {
                { new Guid("1dba94cd-8f1b-431b-a7c0-e37ff31b0c35"), "Sensor" },
                { new Guid("65a47b0a-9d0e-439f-8dca-b3591e2845ce"), "Camera" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "DeviceTypes",
            keyColumn: "Id",
            keyValue: new Guid("1dba94cd-8f1b-431b-a7c0-e37ff31b0c35"));

        migrationBuilder.DeleteData(
            table: "DeviceTypes",
            keyColumn: "Id",
            keyValue: new Guid("65a47b0a-9d0e-439f-8dca-b3591e2845ce"));
    }
}
