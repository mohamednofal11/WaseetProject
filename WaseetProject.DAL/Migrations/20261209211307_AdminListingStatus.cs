using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WaseetProject.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AdminListingStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AdminDecisionAt",
                table: "Properties",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdminReason",
                table: "Properties",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreviousSnapshot",
                table: "Properties",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdminDecisionAt",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "AdminReason",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "PreviousSnapshot",
                table: "Properties");
        }
    }
}
