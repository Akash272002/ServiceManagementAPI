using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceManagementAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddMobileNumberColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MobileNo",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MobileNo",
                table: "Users");
        }
    }
}
