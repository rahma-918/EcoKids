using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcoKids.Migrations
{
    /// <inheritdoc />
    public partial class AjoutProfil : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Age",
                table: "Joueurs",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Avatar",
                table: "Joueurs",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "ProfilCree",
                table: "Joueurs",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Age",
                table: "Joueurs");

            migrationBuilder.DropColumn(
                name: "Avatar",
                table: "Joueurs");

            migrationBuilder.DropColumn(
                name: "ProfilCree",
                table: "Joueurs");
        }
    }
}
