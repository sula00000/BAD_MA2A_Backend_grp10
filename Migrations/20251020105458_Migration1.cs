using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BAD_MA1A_Solution_grp10.Migrations
{
    /// <inheritdoc />
    public partial class Migration1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "FoodSafetyCoursePassed",
                table: "Cooks",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FoodSafetyCoursePassed",
                table: "Cooks");
        }
    }
}
