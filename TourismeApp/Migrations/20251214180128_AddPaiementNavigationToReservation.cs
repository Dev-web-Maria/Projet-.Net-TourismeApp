using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TourismeApp.Migrations
{
    /// <inheritdoc />
    public partial class AddPaiementNavigationToReservation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Commentaire_Offres_OffreTouristiqueId",
                table: "Commentaire");

            migrationBuilder.DropIndex(
                name: "IX_Paiements_ReservationId",
                table: "Paiements");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Commentaire",
                table: "Commentaire");

            migrationBuilder.RenameTable(
                name: "Commentaire",
                newName: "Commentaires");

            migrationBuilder.RenameIndex(
                name: "IX_Commentaire_OffreTouristiqueId",
                table: "Commentaires",
                newName: "IX_Commentaires_OffreTouristiqueId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Commentaires",
                table: "Commentaires",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Paiements_ReservationId",
                table: "Paiements",
                column: "ReservationId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Commentaires_Offres_OffreTouristiqueId",
                table: "Commentaires",
                column: "OffreTouristiqueId",
                principalTable: "Offres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Commentaires_Offres_OffreTouristiqueId",
                table: "Commentaires");

            migrationBuilder.DropIndex(
                name: "IX_Paiements_ReservationId",
                table: "Paiements");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Commentaires",
                table: "Commentaires");

            migrationBuilder.RenameTable(
                name: "Commentaires",
                newName: "Commentaire");

            migrationBuilder.RenameIndex(
                name: "IX_Commentaires_OffreTouristiqueId",
                table: "Commentaire",
                newName: "IX_Commentaire_OffreTouristiqueId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Commentaire",
                table: "Commentaire",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Paiements_ReservationId",
                table: "Paiements",
                column: "ReservationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Commentaire_Offres_OffreTouristiqueId",
                table: "Commentaire",
                column: "OffreTouristiqueId",
                principalTable: "Offres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
