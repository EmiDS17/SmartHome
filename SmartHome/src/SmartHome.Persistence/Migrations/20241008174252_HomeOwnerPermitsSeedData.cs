using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartHome.Persistence.Migrations;

/// <inheritdoc />
public partial class HomeOwnerPermitsSeedData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Permits",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { new Guid("474ea71e-0be6-4d1d-85c7-6439345ef41c"), "ManageDevices" },
                { new Guid("9e02de83-de1b-436f-821c-b85f666bb519"), "CreateHome" },
                { new Guid("a701ee33-558c-449d-b284-fde151084bb7"), "ManageMembers" },
                { new Guid("d8e931a7-8784-440e-a32f-d49ea8303f28"), "ConfigureNotifications" }
            });

        migrationBuilder.InsertData(
            table: "RolePermit",
            columns: new[] { "PermitId", "RoleId" },
            values: new object[,]
            {
                { new Guid("474ea71e-0be6-4d1d-85c7-6439345ef41c"), new Guid("c0fb97d8-e445-42df-8add-16fd240e8b53") },
                { new Guid("9e02de83-de1b-436f-821c-b85f666bb519"), new Guid("c0fb97d8-e445-42df-8add-16fd240e8b53") },
                { new Guid("a701ee33-558c-449d-b284-fde151084bb7"), new Guid("c0fb97d8-e445-42df-8add-16fd240e8b53") },
                { new Guid("d8e931a7-8784-440e-a32f-d49ea8303f28"), new Guid("c0fb97d8-e445-42df-8add-16fd240e8b53") }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("474ea71e-0be6-4d1d-85c7-6439345ef41c"), new Guid("c0fb97d8-e445-42df-8add-16fd240e8b53") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("9e02de83-de1b-436f-821c-b85f666bb519"), new Guid("c0fb97d8-e445-42df-8add-16fd240e8b53") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("a701ee33-558c-449d-b284-fde151084bb7"), new Guid("c0fb97d8-e445-42df-8add-16fd240e8b53") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("d8e931a7-8784-440e-a32f-d49ea8303f28"), new Guid("c0fb97d8-e445-42df-8add-16fd240e8b53") });

        migrationBuilder.DeleteData(
            table: "Permits",
            keyColumn: "Id",
            keyValue: new Guid("474ea71e-0be6-4d1d-85c7-6439345ef41c"));

        migrationBuilder.DeleteData(
            table: "Permits",
            keyColumn: "Id",
            keyValue: new Guid("9e02de83-de1b-436f-821c-b85f666bb519"));

        migrationBuilder.DeleteData(
            table: "Permits",
            keyColumn: "Id",
            keyValue: new Guid("a701ee33-558c-449d-b284-fde151084bb7"));

        migrationBuilder.DeleteData(
            table: "Permits",
            keyColumn: "Id",
            keyValue: new Guid("d8e931a7-8784-440e-a32f-d49ea8303f28"));
    }
}
