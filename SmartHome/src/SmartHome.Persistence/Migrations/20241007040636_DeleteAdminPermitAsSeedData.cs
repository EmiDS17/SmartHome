using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHome.Persistence.Migrations;

/// <inheritdoc />
public partial class DeleteAdminPermitAsSeedData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Permits",
            columns: new[] { "Id", "Name" },
            values: new object[] { new Guid("b5da279c-edcf-4cc7-971f-4e957fa88e4f"), "DeleteAdmin" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Permits",
            keyColumn: "Id",
            keyValue: new Guid("b5da279c-edcf-4cc7-971f-4e957fa88e4f"));
    }
}
