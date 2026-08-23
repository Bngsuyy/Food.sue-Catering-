using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Catering.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddEmailLogBody : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Body",
                table: "EmailLogs",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Body",
                table: "EmailLogs");
        }
    }
}
