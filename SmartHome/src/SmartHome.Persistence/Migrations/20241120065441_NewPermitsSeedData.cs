using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartHome.Persistence.Migrations;

/// <inheritdoc />
public partial class NewPermitsSeedData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "DeviceType",
            table: "Devices",
            type: "nvarchar(21)",
            maxLength: 21,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(8)",
            oldMaxLength: 8);

        migrationBuilder.UpdateData(
            table: "Permits",
            keyColumn: "Id",
            keyValue: new Guid("b1d63ed8-35e9-42a1-b96f-b7cbfbde477b"),
            column: "Name",
            value: "CreateWindowSensor");

        migrationBuilder.InsertData(
            table: "Permits",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { new Guid("05c4f922-2d8a-40e6-8931-4b6ea0ea7021"), "CreateLamp" },
                { new Guid("6701dcd6-e077-4c77-bf52-dbbaf5e24e64"), "CreateMovementSensor" }
            });

        migrationBuilder.InsertData(
            table: "RolePermit",
            columns: new[] { "PermitId", "RoleId" },
            values: new object[,]
            {
                { new Guid("05c4f922-2d8a-40e6-8931-4b6ea0ea7021"), new Guid("05f7d0ea-6983-43e5-868f-2d210cc6830b") },
                { new Guid("6701dcd6-e077-4c77-bf52-dbbaf5e24e64"), new Guid("05f7d0ea-6983-43e5-868f-2d210cc6830b") },
                { new Guid("05c4f922-2d8a-40e6-8931-4b6ea0ea7021"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") },
                { new Guid("6701dcd6-e077-4c77-bf52-dbbaf5e24e64"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("05c4f922-2d8a-40e6-8931-4b6ea0ea7021"), new Guid("05f7d0ea-6983-43e5-868f-2d210cc6830b") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("6701dcd6-e077-4c77-bf52-dbbaf5e24e64"), new Guid("05f7d0ea-6983-43e5-868f-2d210cc6830b") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("05c4f922-2d8a-40e6-8931-4b6ea0ea7021"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("6701dcd6-e077-4c77-bf52-dbbaf5e24e64"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") });

        migrationBuilder.DeleteData(
            table: "Permits",
            keyColumn: "Id",
            keyValue: new Guid("05c4f922-2d8a-40e6-8931-4b6ea0ea7021"));

        migrationBuilder.DeleteData(
            table: "Permits",
            keyColumn: "Id",
            keyValue: new Guid("6701dcd6-e077-4c77-bf52-dbbaf5e24e64"));

        migrationBuilder.AlterColumn<string>(
            name: "DeviceType",
            table: "Devices",
            type: "nvarchar(8)",
            maxLength: 8,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(21)",
            oldMaxLength: 21);

        migrationBuilder.UpdateData(
            table: "Permits",
            keyColumn: "Id",
            keyValue: new Guid("b1d63ed8-35e9-42a1-b96f-b7cbfbde477b"),
            column: "Name",
            value: "CreateSensor");
    }
}
