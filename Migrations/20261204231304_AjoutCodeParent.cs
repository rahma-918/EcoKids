using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcoKids.Migrations
{
    /// <inheritdoc />
    public partial class AjoutCodeParent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CodeParent",
                table: "Joueurs",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CodeParent",
                table: "Joueurs");
        }
    }
}
