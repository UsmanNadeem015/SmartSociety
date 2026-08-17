using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartSociety.Migrations
{
    /// <inheritdoc />
    public partial class UpdateNoticeModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsEmergency",
                table: "Notices",
                newName: "IsPublished");

            migrationBuilder.RenameColumn(
                name: "Content",
                table: "Notices",
                newName: "Description");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsPublished",
                table: "Notices",
                newName: "IsEmergency");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Notices",
                newName: "Content");
        }
    }
}
