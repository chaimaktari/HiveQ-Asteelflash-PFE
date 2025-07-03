using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Examen.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Drop_UserMatricule_Column_Explicit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Supprimer la contrainte de clé étrangère (si elle existe)
            migrationBuilder.DropForeignKey(
                name: "FK_SuivisParReference_Users_UserMatricule",
                table: "SuivisParReference");

            // Supprimer l'index sur UserMatricule (généré automatiquement par EF)
            migrationBuilder.DropIndex(
                name: "IX_SuivisParReference_UserMatricule",
                table: "SuivisParReference");

            // Supprimer la colonne UserMatricule
            migrationBuilder.DropColumn(
                name: "UserMatricule",
                table: "SuivisParReference");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Recréation de la colonne si on fait un rollback
            migrationBuilder.AddColumn<int>(
                name: "UserMatricule",
                table: "SuivisParReference",
                type: "int",
                nullable: true);

            // Recréation de l'index
            migrationBuilder.CreateIndex(
                name: "IX_SuivisParReference_UserMatricule",
                table: "SuivisParReference",
                column: "UserMatricule");

            // Recréation de la contrainte FK
            migrationBuilder.AddForeignKey(
                name: "FK_SuivisParReference_Users_UserMatricule",
                table: "SuivisParReference",
                column: "UserMatricule",
                principalTable: "Users",
                principalColumn: "Matricule");
        }
    }
}
