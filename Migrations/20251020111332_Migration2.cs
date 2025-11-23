using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BAD_MA1A_Solution_grp10.Migrations
{
    /// <inheritdoc />
    public partial class Migration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cpr",
                table: "Cooks");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Cpr",
                table: "Cooks",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
