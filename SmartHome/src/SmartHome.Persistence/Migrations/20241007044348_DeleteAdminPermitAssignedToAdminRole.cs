using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHome.Persistence.Migrations;

/// <inheritdoc />
public partial class DeleteAdminPermitAssignedToAdminRole : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "RolePermit",
            columns: new[] { "PermitId", "RoleId" },
            values: new object[] { new Guid("b5da279c-edcf-4cc7-971f-4e957fa88e4f"), new Guid("9fff7cf5-ae76-4e2a-ade2-6c864937decf") });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "RolePermit",
            keyColumns: new[] { "PermitId", "RoleId" },
            keyValues: new object[] { new Guid("b5da279c-edcf-4cc7-971f-4e957fa88e4f"), new Guid("9fff7cf5-ae76-4e2a-ade2-6c864937decf") });
    }
}
