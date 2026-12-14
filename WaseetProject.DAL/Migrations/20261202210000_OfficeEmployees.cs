using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WaseetProject.DAL.Migrations
{
    /// <summary>
    /// المكاتب والموظفين:
    /// 1) BrokerProfiles.Permissions (صلاحيات الموظف، 0 = مفيش) و BrokerProfiles.IsMembershipActive (عضوية الموظف في المكتب).
    /// 2) جدول PropertyAssignments: سجل إسناد العقارات للموظفين (التكليف الحالي EndedAt = NULL، وواحد بس لكل عقار).
    /// </summary>
    public partial class OfficeEmployees : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsMembershipActive",
                table: "BrokerProfiles",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "Permissions",
                table: "BrokerProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "PropertyAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    AgentUserId = table.Column<int>(type: "int", nullable: false),
                    AssignedByUserId = table.Column<int>(type: "int", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyAssignments_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PropertyAssignments_Users_AgentUserId",
                        column: x => x.AgentUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PropertyAssignments_Users_AssignedByUserId",
                        column: x => x.AssignedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAssignments_AgentUserId_EndedAt",
                table: "PropertyAssignments",
                columns: new[] { "AgentUserId", "EndedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAssignments_AssignedByUserId",
                table: "PropertyAssignments",
                column: "AssignedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAssignments_PropertyId",
                table: "PropertyAssignments",
                column: "PropertyId",
                unique: true,
                filter: "[EndedAt] IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PropertyAssignments");

            migrationBuilder.DropColumn(
                name: "Permissions",
                table: "BrokerProfiles");

            migrationBuilder.DropColumn(
                name: "IsMembershipActive",
                table: "BrokerProfiles");
        }
    }
}
