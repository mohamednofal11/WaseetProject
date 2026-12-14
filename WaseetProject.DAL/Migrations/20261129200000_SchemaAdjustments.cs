using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WaseetProject.DAL.Migrations
{
    /// <summary>
    /// 1) BrokerProfiles.CompanyId يبقى nullable (السمسار المستقل ملوش مكتب) والـ FK بقى SET NULL.
    /// 2) Properties.RentPeriod يبقى nullable (عقار البيع ملوش فترة إيجار) + تنضيف القيم القديمة (0 → NULL).
    /// 3) Unique index على Users.Email.
    /// </summary>
    public partial class SchemaAdjustments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BrokerProfiles_Companies_CompanyId",
                table: "BrokerProfiles");

            migrationBuilder.AlterColumn<int>(
                name: "RentPeriod",
                table: "Properties",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "CompanyId",
                table: "BrokerProfiles",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            // عقارات البيع كانت متخزنة RentPeriod = 0؛ دلوقتي بتبقى NULL (ListingType: Sale = 1, Rent = 2).
            migrationBuilder.Sql("UPDATE [Properties] SET [RentPeriod] = NULL WHERE [ListingType] <> 2");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BrokerProfiles_Companies_CompanyId",
                table: "BrokerProfiles",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BrokerProfiles_Companies_CompanyId",
                table: "BrokerProfiles");

            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                table: "Users");

            // الرجوع للـ schema القديم: القيم الفاضية مش مسموحة فيه.
            migrationBuilder.Sql("UPDATE [Properties] SET [RentPeriod] = 0 WHERE [RentPeriod] IS NULL");
            migrationBuilder.Sql("DELETE FROM [BrokerProfiles] WHERE [CompanyId] IS NULL");

            migrationBuilder.AlterColumn<int>(
                name: "RentPeriod",
                table: "Properties",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CompanyId",
                table: "BrokerProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BrokerProfiles_Companies_CompanyId",
                table: "BrokerProfiles",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
