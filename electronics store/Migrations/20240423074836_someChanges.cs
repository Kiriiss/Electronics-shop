using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace electronics_store.Migrations
{
    public partial class someChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "incBasket",
                table: "Increments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "incBasketItem",
                table: "Increments",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "incBasket",
                table: "Increments");

            migrationBuilder.DropColumn(
                name: "incBasketItem",
                table: "Increments");
        }
    }
}
