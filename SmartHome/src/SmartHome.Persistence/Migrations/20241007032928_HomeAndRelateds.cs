using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartHome.Persistence.Migrations;

/// <inheritdoc />
public partial class HomeAndRelateds : Migration
{
        /// <inheritdoc />
            protected override void Up(MigrationBuilder migrationBuilder)
            {
                migrationBuilder.AddColumn<string>(
                    name: "Photo",
                    table: "Users",
                    type: "nvarchar(max)",
                    nullable: false,
                    defaultValue: string.Empty);

                migrationBuilder.CreateTable(
                    name: "Homes",
                    columns: table => new
                    {
                        Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                        AddressStreet = table.Column<string>(type: "nvarchar(max)", nullable: false),
                        AddressNumber = table.Column<int>(type: "int", nullable: false),
                        Latitude = table.Column<string>(type: "nvarchar(max)", nullable: false),
                        Longitude = table.Column<string>(type: "nvarchar(max)", nullable: false),
                        NumberOfResidents = table.Column<int>(type: "int", nullable: false)
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_Homes", x => x.Id);
                    });

                migrationBuilder.CreateTable(
                    name: "AssociatedDevice",
                    columns: table => new
                    {
                    HomeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeviceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HardwareId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsConnected = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssociatedDevice", x => new { x.DeviceId, x.HomeId });
                    table.ForeignKey(
                        name: "FK_AssociatedDevice_Homes_HomeId",
                        column: x => x.HomeId,
                        principalTable: "Homes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssociatedHomes",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HomeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsOwner = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssociatedHomes", x => new { x.UserId, x.HomeId });
                    table.ForeignKey(
                        name: "FK_AssociatedHomes_Homes_HomeId",
                        column: x => x.HomeId,
                        principalTable: "Homes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssociatedHomes_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HomePermit",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssociatedHomeHomeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AssociatedHomeUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomePermit", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HomePermit_AssociatedHomes_AssociatedHomeUserId_AssociatedHomeHomeId",
                        columns: x => new { x.AssociatedHomeUserId, x.AssociatedHomeHomeId },
                        principalTable: "AssociatedHomes",
                        principalColumns: new[] { "UserId", "HomeId" });
                });

            migrationBuilder.InsertData(
                table: "HomePermit",
                columns: new[] { "Id", "AssociatedHomeHomeId", "AssociatedHomeUserId", "Name" },
                values: new object[,]
                {
                    { new Guid("3410b141-f8f2-494f-b596-ba4dc8e3de10"), null, null, "AddDevices" },
                    { new Guid("3aed758a-a421-40a0-8d99-58b6abb385a5"), null, null, "ReceiveNotifications" },
                    { new Guid("58be7da9-316c-4c05-97b4-c39b84b3d245"), null, null, "ListDevices" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssociatedDevice_HomeId",
                table: "AssociatedDevice",
                column: "HomeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssociatedHomes_HomeId",
                table: "AssociatedHomes",
                column: "HomeId");

            migrationBuilder.CreateIndex(
                name: "IX_HomePermit_AssociatedHomeUserId_AssociatedHomeHomeId",
                table: "HomePermit",
                columns: new[] { "AssociatedHomeUserId", "AssociatedHomeHomeId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssociatedDevice");

            migrationBuilder.DropTable(
                name: "HomePermit");

            migrationBuilder.DropTable(
                name: "AssociatedHomes");

            migrationBuilder.DropTable(
                name: "Homes");

            migrationBuilder.DropColumn(
                name: "Photo",
                table: "Users");
        }
}
