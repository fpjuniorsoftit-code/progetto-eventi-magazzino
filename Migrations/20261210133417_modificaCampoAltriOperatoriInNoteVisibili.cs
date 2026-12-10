using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionEventiMagazzino.Migrations
{
    /// <inheritdoc />
    public partial class modificaCampoAltriOperatoriInNoteVisibili : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "altriOperatori",
                table: "Events",
                newName: "noteVisibili");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) //il metodo down annulla le modifiche
        {
            migrationBuilder.RenameColumn(
                name: "noteVisibili",
                table: "Events",
                newName: "altriOperatori");
        }
    }
}
