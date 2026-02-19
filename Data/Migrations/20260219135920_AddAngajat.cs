using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AtelierCeasuri.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAngajat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AngajatId",
                table: "Reparatii",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Angajati",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nume = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Angajati", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reparatii_AngajatId",
                table: "Reparatii",
                column: "AngajatId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reparatii_Angajati_AngajatId",
                table: "Reparatii",
                column: "AngajatId",
                principalTable: "Angajati",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reparatii_Angajati_AngajatId",
                table: "Reparatii");

            migrationBuilder.DropTable(
                name: "Angajati");

            migrationBuilder.DropIndex(
                name: "IX_Reparatii_AngajatId",
                table: "Reparatii");

            migrationBuilder.DropColumn(
                name: "AngajatId",
                table: "Reparatii");
        }
    }
}
