using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartHome.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateRoom_Permit_and_Rooms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                name: "Homes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                name: "Permits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HomeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => new { x.Name, x.HomeId });
                    table.ForeignKey(
                        name: "FK_Rooms_Homes_HomeId",
                        column: x => x.HomeId,
                        principalTable: "Homes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Password = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Photo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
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
                name: "Companies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Rut = table.Column<int>(type: "int", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LogoPath = table.Column<string>(type: "nvarchar(75)", maxLength: 75, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Companies_Users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sessions",
                columns: table => new
                {
                    Token = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sessions", x => x.Token);
                    table.ForeignKey(
                        name: "FK_Sessions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HomePermits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssociatedHomeHomeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AssociatedHomeUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomePermits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HomePermits_AssociatedHomes_AssociatedHomeUserId_AssociatedHomeHomeId",
                        columns: x => new { x.AssociatedHomeUserId, x.AssociatedHomeHomeId },
                        principalTable: "AssociatedHomes",
                        principalColumns: new[] { "UserId", "HomeId" });
                });

            migrationBuilder.CreateTable(
                name: "Devices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Modelo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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

            migrationBuilder.CreateTable(
                name: "AssociatedDevice",
                columns: table => new
                {
                    HomeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeviceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HardwareId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Alias = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsConnected = table.Column<bool>(type: "bit", nullable: false),
                    RoomHomeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RoomName = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssociatedDevice", x => new { x.DeviceId, x.HomeId });
                    table.ForeignKey(
                        name: "FK_AssociatedDevice_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssociatedDevice_Homes_HomeId",
                        column: x => x.HomeId,
                        principalTable: "Homes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssociatedDevice_Rooms_RoomName_RoomHomeId",
                        columns: x => new { x.RoomName, x.RoomHomeId },
                        principalTable: "Rooms",
                        principalColumns: new[] { "Name", "HomeId" });
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HomeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeviceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeviceHomeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NotificationType = table.Column<int>(type: "int", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AssociatedHomeHomeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AssociatedHomeUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_AssociatedDevice_DeviceId_DeviceHomeId",
                        columns: x => new { x.DeviceId, x.DeviceHomeId },
                        principalTable: "AssociatedDevice",
                        principalColumns: new[] { "DeviceId", "HomeId" });
                    table.ForeignKey(
                        name: "FK_Notifications_AssociatedHomes_AssociatedHomeUserId_AssociatedHomeHomeId",
                        columns: x => new { x.AssociatedHomeUserId, x.AssociatedHomeHomeId },
                        principalTable: "AssociatedHomes",
                        principalColumns: new[] { "UserId", "HomeId" });
                    table.ForeignKey(
                        name: "FK_Notifications_Homes_HomeId",
                        column: x => x.HomeId,
                        principalTable: "Homes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "DeviceTypes",
                columns: new[] { "Id", "Type" },
                values: new object[,]
                {
                    { new Guid("8ba9f38b-93d8-4abd-a9e6-021b4eab33e2"), "Sensor" },
                    { new Guid("c54f51e4-9960-44bf-8802-0c796d1ed8d8"), "Camera" }
                });

            migrationBuilder.InsertData(
                table: "HomePermits",
                columns: new[] { "Id", "AssociatedHomeHomeId", "AssociatedHomeUserId", "Name" },
                values: new object[,]
                {
                    { new Guid("3410b141-f8f2-494f-b596-ba4dc8e3de10"), null, null, "AddDevices" },
                    { new Guid("3aed758a-a421-40a0-8d99-58b6abb385a5"), null, null, "ReceiveNotifications" },
                    { new Guid("58be7da9-316c-4c05-97b4-c39b84b3d245"), null, null, "ListDevices" },
                    { new Guid("6e2a6110-046a-405b-8a34-70c6542a29fe"), null, null, "CreateRoom" }
                });

            migrationBuilder.InsertData(
                table: "Permits",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("474ea71e-0be6-4d1d-85c7-6439345ef41c"), "ManageDevices" },
                    { new Guid("67e2bf41-d441-4e3b-a792-16fb83222cb6"), "CreateAdmin" },
                    { new Guid("898f5dab-c255-46ef-8779-765e87e3b409"), "ViewAllAccounts" },
                    { new Guid("9e02de83-de1b-436f-821c-b85f666bb519"), "CreateHome" },
                    { new Guid("a115b085-47dd-417c-b622-ac65cf852348"), "ViewAllCompanies" },
                    { new Guid("a701ee33-558c-449d-b284-fde151084bb7"), "ManageMembers" },
                    { new Guid("b08e0347-1085-4e10-a4a6-c5c2618dc0ce"), "CreateCompany" },
                    { new Guid("b1d63ed8-35e9-42a1-b96f-b7cbfbde477b"), "CreateSensor" },
                    { new Guid("b5da279c-edcf-4cc7-971f-4e957fa88e4f"), "DeleteAdmin" },
                    { new Guid("bed646c9-53d9-4141-84a5-046edb70c11c"), "CreateCamera" },
                    { new Guid("d8e931a7-8784-440e-a32f-d49ea8303f28"), "ConfigureNotifications" },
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
                    { new Guid("b5da279c-edcf-4cc7-971f-4e957fa88e4f"), new Guid("9fff7cf5-ae76-4e2a-ade2-6c864937decf") },
                    { new Guid("e6cc0816-f1db-4840-80bc-9fd861813084"), new Guid("9fff7cf5-ae76-4e2a-ade2-6c864937decf") },
                    { new Guid("474ea71e-0be6-4d1d-85c7-6439345ef41c"), new Guid("c0fb97d8-e445-42df-8add-16fd240e8b53") },
                    { new Guid("9e02de83-de1b-436f-821c-b85f666bb519"), new Guid("c0fb97d8-e445-42df-8add-16fd240e8b53") },
                    { new Guid("a701ee33-558c-449d-b284-fde151084bb7"), new Guid("c0fb97d8-e445-42df-8add-16fd240e8b53") },
                    { new Guid("d8e931a7-8784-440e-a32f-d49ea8303f28"), new Guid("c0fb97d8-e445-42df-8add-16fd240e8b53") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssociatedDevice_HomeId",
                table: "AssociatedDevice",
                column: "HomeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssociatedDevice_RoomName_RoomHomeId",
                table: "AssociatedDevice",
                columns: new[] { "RoomName", "RoomHomeId" });

            migrationBuilder.CreateIndex(
                name: "IX_AssociatedHomes_HomeId",
                table: "AssociatedHomes",
                column: "HomeId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_OwnerId",
                table: "Companies",
                column: "OwnerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Devices_CompanyId",
                table: "Devices",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Devices_TypeId",
                table: "Devices",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HomePermits_AssociatedHomeUserId_AssociatedHomeHomeId",
                table: "HomePermits",
                columns: new[] { "AssociatedHomeUserId", "AssociatedHomeHomeId" });

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_AssociatedHomeUserId_AssociatedHomeHomeId",
                table: "Notifications",
                columns: new[] { "AssociatedHomeUserId", "AssociatedHomeHomeId" });

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_DeviceId_DeviceHomeId",
                table: "Notifications",
                columns: new[] { "DeviceId", "DeviceHomeId" });

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_HomeId",
                table: "Notifications",
                column: "HomeId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermit_PermitId",
                table: "RolePermit",
                column: "PermitId");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_HomeId",
                table: "Rooms",
                column: "HomeId");

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_UserId",
                table: "Sessions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HomePermits");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "RolePermit");

            migrationBuilder.DropTable(
                name: "Sessions");

            migrationBuilder.DropTable(
                name: "AssociatedDevice");

            migrationBuilder.DropTable(
                name: "AssociatedHomes");

            migrationBuilder.DropTable(
                name: "Permits");

            migrationBuilder.DropTable(
                name: "Devices");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropTable(
                name: "DeviceTypes");

            migrationBuilder.DropTable(
                name: "Homes");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
