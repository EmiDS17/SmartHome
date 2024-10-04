using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHome.Persistence.Migrations;

/// <inheritdoc />
public partial class DeviceEntityIntegrated : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Users_Roles_RoleId",
            table: "Users");

        migrationBuilder.AlterColumn<Guid>(
            name: "RoleId",
            table: "Users",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);

        migrationBuilder.AlterColumn<Guid>(
            name: "Id",
            table: "Roles",
            type: "uniqueidentifier",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int")
            .OldAnnotation("SqlServer:Identity", "1, 1");

        migrationBuilder.AlterColumn<Guid>(
            name: "RoleId",
            table: "Permits",
            type: "uniqueidentifier",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);

        migrationBuilder.AlterColumn<Guid>(
            name: "Id",
            table: "Permits",
            type: "uniqueidentifier",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int")
            .OldAnnotation("SqlServer:Identity", "1, 1");

        migrationBuilder.CreateTable(
            name: "DeviceTypes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Type = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DeviceTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Devices",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Model = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Photos = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DeviceType = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                SupportsMotionDetection = table.Column<bool>(type: "bit", nullable: true),
                SupportsPersonDetection = table.Column<bool>(type: "bit", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Devices", x => x.Id);
                table.ForeignKey(
                    name: "FK_Devices_Companies_CompanyId",
                    column: x => x.CompanyId,
                    principalTable: "Companies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Devices_DeviceTypes_TypeId",
                    column: x => x.TypeId,
                    principalTable: "DeviceTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Devices_CompanyId",
            table: "Devices",
            column: "CompanyId");

        migrationBuilder.CreateIndex(
            name: "IX_Devices_TypeId",
            table: "Devices",
            column: "TypeId");

        migrationBuilder.AddForeignKey(
            name: "FK_Users_Roles_RoleId",
            table: "Users",
            column: "RoleId",
            principalTable: "Roles",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Users_Roles_RoleId",
            table: "Users");

        migrationBuilder.DropTable(
            name: "Devices");

        migrationBuilder.DropTable(
            name: "DeviceTypes");

        migrationBuilder.AlterColumn<int>(
            name: "RoleId",
            table: "Users",
            type: "int",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier");

        migrationBuilder.AlterColumn<int>(
            name: "Id",
            table: "Roles",
            type: "int",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier")
            .Annotation("SqlServer:Identity", "1, 1");

        migrationBuilder.AlterColumn<int>(
            name: "RoleId",
            table: "Permits",
            type: "int",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier",
            oldNullable: true);

        migrationBuilder.AlterColumn<int>(
            name: "Id",
            table: "Permits",
            type: "int",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier")
            .Annotation("SqlServer:Identity", "1, 1");

        migrationBuilder.AddForeignKey(
            name: "FK_Users_Roles_RoleId",
            table: "Users",
            column: "RoleId",
            principalTable: "Roles",
            principalColumn: "Id");
    }
}
