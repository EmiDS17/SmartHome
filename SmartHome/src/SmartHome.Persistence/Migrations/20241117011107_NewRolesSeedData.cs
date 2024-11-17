using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartHome.Persistence.Migrations;

/// <inheritdoc />
public partial class NewRolesSeedData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Roles",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677"), "AdminAndHomeOwner" },
                { new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c"), "CompanyAndHomeOwner" }
            });

        migrationBuilder.InsertData(
            table: "RolePermit",
            columns: new[] { "PermitId", "RoleId" },
            values: new object[,]
            {
                { new Guid("474ea71e-0be6-4d1d-85c7-6439345ef41c"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") },
                { new Guid("67e2bf41-d441-4e3b-a792-16fb83222cb6"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") },
                { new Guid("898f5dab-c255-46ef-8779-765e87e3b409"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") },
                { new Guid("9e02de83-de1b-436f-821c-b85f666bb519"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") },
                { new Guid("a115b085-47dd-417c-b622-ac65cf852348"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") },
                { new Guid("a701ee33-558c-449d-b284-fde151084bb7"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") },
                { new Guid("b5da279c-edcf-4cc7-971f-4e957fa88e4f"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") },
                { new Guid("d8e931a7-8784-440e-a32f-d49ea8303f28"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") },
                { new Guid("e6cc0816-f1db-4840-80bc-9fd861813084"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") },
                { new Guid("474ea71e-0be6-4d1d-85c7-6439345ef41c"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") },
                { new Guid("9e02de83-de1b-436f-821c-b85f666bb519"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") },
                { new Guid("a701ee33-558c-449d-b284-fde151084bb7"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") },
                { new Guid("b08e0347-1085-4e10-a4a6-c5c2618dc0ce"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") },
                { new Guid("b1d63ed8-35e9-42a1-b96f-b7cbfbde477b"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") },
                { new Guid("bed646c9-53d9-4141-84a5-046edb70c11c"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") },
                { new Guid("d8e931a7-8784-440e-a32f-d49ea8303f28"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("474ea71e-0be6-4d1d-85c7-6439345ef41c"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("67e2bf41-d441-4e3b-a792-16fb83222cb6"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("898f5dab-c255-46ef-8779-765e87e3b409"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("9e02de83-de1b-436f-821c-b85f666bb519"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("a115b085-47dd-417c-b622-ac65cf852348"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("a701ee33-558c-449d-b284-fde151084bb7"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("b5da279c-edcf-4cc7-971f-4e957fa88e4f"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("d8e931a7-8784-440e-a32f-d49ea8303f28"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("e6cc0816-f1db-4840-80bc-9fd861813084"), new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("474ea71e-0be6-4d1d-85c7-6439345ef41c"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("9e02de83-de1b-436f-821c-b85f666bb519"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("a701ee33-558c-449d-b284-fde151084bb7"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("b08e0347-1085-4e10-a4a6-c5c2618dc0ce"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("b1d63ed8-35e9-42a1-b96f-b7cbfbde477b"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("bed646c9-53d9-4141-84a5-046edb70c11c"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") });

        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("d8e931a7-8784-440e-a32f-d49ea8303f28"), new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c") });

        migrationBuilder.DeleteData(
            table: "Roles",
            keyColumn: "Id",
            keyValue: new Guid("9b3301e3-3d1e-4f92-9eda-df750d93d677"));

        migrationBuilder.DeleteData(
            table: "Roles",
            keyColumn: "Id",
            keyValue: new Guid("f2ccdda8-929b-4ba6-abcc-53d061b5246c"));
    }
}

