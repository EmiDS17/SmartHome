using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartHome.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RolePermitAndSeedDataConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Permits_Roles_RoleId",
                table: "Permits");

            migrationBuilder.DropIndex(
                name: "IX_Permits_RoleId",
                table: "Permits");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "Permits");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Permits",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.CreateTable(
                name: "RolePermit",
                columns: table => new
                {
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PermitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermit", x => new { x.RoleId, x.PermitId });
                    table.ForeignKey(
                        name: "FK_RolePermit_Permits_PermitId",
                        column: x => x.PermitId,
                        principalTable: "Permits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermit_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Permits",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("67e2bf41-d441-4e3b-a792-16fb83222cb6"), "CreateAdmin" },
                    { new Guid("898f5dab-c255-46ef-8779-765e87e3b409"), "ViewAllAccounts" },
                    { new Guid("a115b085-47dd-417c-b622-ac65cf852348"), "ViewAllCompanies" },
                    { new Guid("b08e0347-1085-4e10-a4a6-c5c2618dc0ce"), "CreateCompany" },
                    { new Guid("b1d63ed8-35e9-42a1-b96f-b7cbfbde477b"), "CreateSensor" },
                    { new Guid("bed646c9-53d9-4141-84a5-046edb70c11c"), "CreateCamera" },
                    { new Guid("e6cc0816-f1db-4840-80bc-9fd861813084"), "CreateCompanyOwner" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("05f7d0ea-6983-43e5-868f-2d210cc6830b"), "CompanyOwner" },
                    { new Guid("9fff7cf5-ae76-4e2a-ade2-6c864937decf"), "Admin" },
                    { new Guid("c0fb97d8-e445-42df-8add-16fd240e8b53"), "HomeOwner" }
                });

            migrationBuilder.InsertData(
                table: "RolePermit",
                columns: new[] { "PermitId", "RoleId" },
                values: new object[,]
                {
                    { new Guid("b08e0347-1085-4e10-a4a6-c5c2618dc0ce"), new Guid("05f7d0ea-6983-43e5-868f-2d210cc6830b") },
                    { new Guid("b1d63ed8-35e9-42a1-b96f-b7cbfbde477b"), new Guid("05f7d0ea-6983-43e5-868f-2d210cc6830b") },
                    { new Guid("bed646c9-53d9-4141-84a5-046edb70c11c"), new Guid("05f7d0ea-6983-43e5-868f-2d210cc6830b") },
                    { new Guid("67e2bf41-d441-4e3b-a792-16fb83222cb6"), new Guid("9fff7cf5-ae76-4e2a-ade2-6c864937decf") },
                    { new Guid("898f5dab-c255-46ef-8779-765e87e3b409"), new Guid("9fff7cf5-ae76-4e2a-ade2-6c864937decf") },
                    { new Guid("a115b085-47dd-417c-b622-ac65cf852348"), new Guid("9fff7cf5-ae76-4e2a-ade2-6c864937decf") },
                    { new Guid("e6cc0816-f1db-4840-80bc-9fd861813084"), new Guid("9fff7cf5-ae76-4e2a-ade2-6c864937decf") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_RolePermit_PermitId",
                table: "RolePermit",
                column: "PermitId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RolePermit");

            migrationBuilder.DeleteData(
                table: "Permits",
                keyColumn: "Id",
                keyValue: new Guid("67e2bf41-d441-4e3b-a792-16fb83222cb6"));

            migrationBuilder.DeleteData(
                table: "Permits",
                keyColumn: "Id",
                keyValue: new Guid("898f5dab-c255-46ef-8779-765e87e3b409"));

            migrationBuilder.DeleteData(
                table: "Permits",
                keyColumn: "Id",
                keyValue: new Guid("a115b085-47dd-417c-b622-ac65cf852348"));

            migrationBuilder.DeleteData(
                table: "Permits",
                keyColumn: "Id",
                keyValue: new Guid("b08e0347-1085-4e10-a4a6-c5c2618dc0ce"));

            migrationBuilder.DeleteData(
                table: "Permits",
                keyColumn: "Id",
                keyValue: new Guid("b1d63ed8-35e9-42a1-b96f-b7cbfbde477b"));

            migrationBuilder.DeleteData(
                table: "Permits",
                keyColumn: "Id",
                keyValue: new Guid("bed646c9-53d9-4141-84a5-046edb70c11c"));

            migrationBuilder.DeleteData(
                table: "Permits",
                keyColumn: "Id",
                keyValue: new Guid("e6cc0816-f1db-4840-80bc-9fd861813084"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("05f7d0ea-6983-43e5-868f-2d210cc6830b"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("9fff7cf5-ae76-4e2a-ade2-6c864937decf"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("c0fb97d8-e445-42df-8add-16fd240e8b53"));

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Permits");

            migrationBuilder.AddColumn<Guid>(
                name: "RoleId",
                table: "Permits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Permits_RoleId",
                table: "Permits",
                column: "RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Permits_Roles_RoleId",
                table: "Permits",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id");
        }
    }
}
