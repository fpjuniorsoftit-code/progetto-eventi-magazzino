
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionEventiMagazzino.Migrations
{
    public partial class NormalizzazioneVettoriDescrizioni : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Crea la tabella delle descrizioni.
            migrationBuilder.CreateTable(
                name: "Descrizioni",
                columns: table => new
                {
                    descrizioneID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    descrizione = table.Column<string>(
                        type: "nvarchar(255)",
                        maxLength: 255,
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Descrizioni", x => x.descrizioneID);
                });

            // 2. Crea la tabella dei vettori.
            migrationBuilder.CreateTable(
                name: "Vettori",
                columns: table => new
                {
                    vettoreID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    nomeVettore = table.Column<string>(
                        type: "nvarchar(30)",
                        maxLength: 30,
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vettori", x => x.vettoreID);
                });

            // 3. Verifica che le descrizioni esistenti non superino 255 caratteri.
            // DATALENGTH considera anche gli spazi finali.
            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1
                    FROM Events
                    WHERE DATALENGTH(evento) > 510
                )
                BEGIN
                    THROW 51000, 'Esistono descrizioni evento superiori a 255 caratteri.', 1;
                END;
            ");

            // 4. Copia le descrizioni esistenti nella nuova tabella.
            // I valori vuoti vengono uniformati a 'Non specificato'.
            migrationBuilder.Sql(@"
                INSERT INTO Descrizioni (descrizione)
                SELECT DISTINCT
                    CASE
                        WHEN evento IS NULL OR LTRIM(RTRIM(evento)) = N''
                            THEN N'Non specificato'
                        ELSE evento
                    END
                FROM Events;
            ");

            // 5. Copia i vettori esistenti nella nuova tabella.
            // I valori vuoti vengono uniformati a 'Non specificato'.
            migrationBuilder.Sql(@"
                INSERT INTO Vettori (nomeVettore)
                SELECT DISTINCT
                    CASE
                        WHEN vettore IS NULL OR LTRIM(RTRIM(vettore)) = N''
                            THEN N'Non specificato'
                        ELSE vettore
                    END
                FROM Events;
            ");

            // 6. Aggiunge temporaneamente gli ID alle righe degli eventi.
            // Le colonne sono nullable finché non termina l'associazione.
            migrationBuilder.AddColumn<int>(
                name: "descrizioneID",
                table: "Events",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "vettoreID",
                table: "Events",
                type: "int",
                nullable: true);

            // 7. Collega ogni evento alla propria descrizione.
            migrationBuilder.Sql(@"
                UPDATE e
                SET e.descrizioneID = d.descrizioneID
                FROM Events e
                INNER JOIN Descrizioni d
                    ON d.descrizione =
                        CASE
                            WHEN e.evento IS NULL OR LTRIM(RTRIM(e.evento)) = N''
                                THEN N'Non specificato'
                            ELSE e.evento
                        END;
            ");

            // 8. Collega ogni evento al proprio vettore.
            migrationBuilder.Sql(@"
                UPDATE e
                SET e.vettoreID = v.vettoreID
                FROM Events e
                INNER JOIN Vettori v
                    ON v.nomeVettore =
                        CASE
                            WHEN e.vettore IS NULL OR LTRIM(RTRIM(e.vettore)) = N''
                                THEN N'Non specificato'
                            ELSE e.vettore
                        END;
            ");

            // 9. Verifica che tutti gli eventi abbiano ricevuto entrambi gli ID.
            // Se manca un'associazione, THROW interrompe la migration.
            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1
                    FROM Events
                    WHERE descrizioneID IS NULL OR vettoreID IS NULL
                )
                BEGIN
                    THROW 51001, 'Alcuni eventi non hanno ricevuto gli ID di descrizione o vettore.', 1;
                END;
            ");

            // 10. Rende obbligatori gli ID dopo aver completato il trasferimento.
            migrationBuilder.AlterColumn<int>(
                name: "descrizioneID",
                table: "Events",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "vettoreID",
                table: "Events",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            // 11. Crea gli indici per le nuove chiavi esterne.
            migrationBuilder.CreateIndex(
                name: "IX_Events_descrizioneID",
                table: "Events",
                column: "descrizioneID");

            migrationBuilder.CreateIndex(
                name: "IX_Events_vettoreID",
                table: "Events",
                column: "vettoreID");

            // 12. Crea le relazioni tra Events e le tabelle di riferimento.
            migrationBuilder.AddForeignKey(
                name: "FK_Events_Descrizioni_descrizioneID",
                table: "Events",
                column: "descrizioneID",
                principalTable: "Descrizioni",
                principalColumn: "descrizioneID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Events_Vettori_vettoreID",
                table: "Events",
                column: "vettoreID",
                principalTable: "Vettori",
                principalColumn: "vettoreID",
                onDelete: ReferentialAction.Restrict);

            // 13. Elimina le vecchie colonne solo dopo aver trasferito i dati.
            migrationBuilder.DropColumn(
                name: "evento",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "vettore",
                table: "Events");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 1. Rimuove le chiavi esterne.
            migrationBuilder.DropForeignKey(
                name: "FK_Events_Descrizioni_descrizioneID",
                table: "Events");

            migrationBuilder.DropForeignKey(
                name: "FK_Events_Vettori_vettoreID",
                table: "Events");

            // 2. Rimuove gli indici delle chiavi esterne.
            migrationBuilder.DropIndex(
                name: "IX_Events_descrizioneID",
                table: "Events");

            migrationBuilder.DropIndex(
                name: "IX_Events_vettoreID",
                table: "Events");

            // 3. Ricrea le vecchie colonne testuali.
            migrationBuilder.AddColumn<string>(
                name: "evento",
                table: "Events",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "vettore",
                table: "Events",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            // 4. Ripristina le descrizioni associate agli eventi.
            migrationBuilder.Sql(@"
                UPDATE e
                SET e.evento = d.descrizione
                FROM Events e
                INNER JOIN Descrizioni d
                    ON e.descrizioneID = d.descrizioneID;
            ");

            // 5. Ripristina i vettori associati agli eventi.
            migrationBuilder.Sql(@"
                UPDATE e
                SET e.vettore = v.nomeVettore
                FROM Events e
                INNER JOIN Vettori v
                    ON e.vettoreID = v.vettoreID;
            ");

            // 6. Ripristina i vincoli originali delle vecchie colonne.
            migrationBuilder.AlterColumn<string>(
                name: "evento",
                table: "Events",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "vettore",
                table: "Events",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30,
                oldNullable: true);

            // 7. Elimina gli ID aggiunti durante la normalizzazione.
            migrationBuilder.DropColumn(
                name: "descrizioneID",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "vettoreID",
                table: "Events");

            // 8. Elimina le nuove tabelle di riferimento.
            migrationBuilder.DropTable(
                name: "Descrizioni");

            migrationBuilder.DropTable(
                name: "Vettori");
        }
    }
}
