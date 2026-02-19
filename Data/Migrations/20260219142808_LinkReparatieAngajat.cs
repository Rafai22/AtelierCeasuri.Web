using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AtelierCeasuri.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class LinkReparatieAngajat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reparatii_Angajati_AngajatId",
                table: "Reparatii");

            migrationBuilder.AlterColumn<int>(
                name: "AngajatId",
                table: "Reparatii",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Reparatii_Angajati_AngajatId",
                table: "Reparatii",
                column: "AngajatId",
                principalTable: "Angajati",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reparatii_Angajati_AngajatId",
                table: "Reparatii");

            migrationBuilder.AlterColumn<int>(
                name: "AngajatId",
                table: "Reparatii",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Reparatii_Angajati_AngajatId",
                table: "Reparatii",
                column: "AngajatId",
                principalTable: "Angajati",
                principalColumn: "Id");
        }
    }
}
