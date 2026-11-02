using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace nutrieat.API.Migrations
{
    /// <inheritdoc />
    public partial class Createcanteentableandatattributetoadmintable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "cantina_id",
                table: "admin",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "cantina",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nome = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cantina", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_admin_cantina_id",
                table: "admin",
                column: "cantina_id");

            migrationBuilder.AddForeignKey(
                name: "FK_admin_cantina_cantina_id",
                table: "admin",
                column: "cantina_id",
                principalTable: "cantina",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_admin_cantina_cantina_id",
                table: "admin");

            migrationBuilder.DropTable(
                name: "cantina");

            migrationBuilder.DropIndex(
                name: "IX_admin_cantina_id",
                table: "admin");

            migrationBuilder.DropColumn(
                name: "cantina_id",
                table: "admin");
        }
    }
}
