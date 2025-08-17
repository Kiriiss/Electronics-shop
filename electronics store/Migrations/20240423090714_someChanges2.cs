using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace electronics_store.Migrations
{
    public partial class someChanges2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "incUser",
                table: "Increments",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "incUser",
                table: "Increments");
        }
    }
}
