using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHome.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateRoom_Permit_and_Rooms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RoomHomeId",
                table: "AssociatedDevice",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RoomName",
                table: "AssociatedDevice",
                type: "nvarchar(450)",
                nullable: true);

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

            migrationBuilder.InsertData(
                table: "HomePermits",
                columns: new[] { "Id", "AssociatedHomeHomeId", "AssociatedHomeUserId", "Name" },
                values: new object[] { new Guid("6e2a6110-046a-405b-8a34-70c6542a29fe"), null, null, "CreateRoom" });

            migrationBuilder.CreateIndex(
                name: "IX_AssociatedDevice_RoomName_RoomHomeId",
                table: "AssociatedDevice",
                columns: new[] { "RoomName", "RoomHomeId" });

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_HomeId",
                table: "Rooms",
                column: "HomeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssociatedDevice_Rooms_RoomName_RoomHomeId",
                table: "AssociatedDevice",
                columns: new[] { "RoomName", "RoomHomeId" },
                principalTable: "Rooms",
                principalColumns: new[] { "Name", "HomeId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssociatedDevice_Rooms_RoomName_RoomHomeId",
                table: "AssociatedDevice");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropIndex(
                name: "IX_AssociatedDevice_RoomName_RoomHomeId",
                table: "AssociatedDevice");

            migrationBuilder.DeleteData(
                table: "HomePermits",
                keyColumn: "Id",
                keyValue: new Guid("6e2a6110-046a-405b-8a34-70c6542a29fe"));

            migrationBuilder.DropColumn(
                name: "RoomHomeId",
                table: "AssociatedDevice");

            migrationBuilder.DropColumn(
                name: "RoomName",
                table: "AssociatedDevice");
        }
    }
}
