using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreInventoryWeb.Migrations
{
    /// <inheritdoc />
    public partial class AddIsMainAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsMainAdmin",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsMainAdmin",
                table: "AspNetUsers");
        }
    }
}
