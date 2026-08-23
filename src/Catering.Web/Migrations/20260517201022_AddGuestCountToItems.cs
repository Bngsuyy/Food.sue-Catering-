using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Catering.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddGuestCountToItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GuestCount",
                table: "OrderItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GuestCount",
                table: "CartItems",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GuestCount",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "GuestCount",
                table: "CartItems");
        }
    }
}
