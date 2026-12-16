using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Examen.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AjoutTablesSprint3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Absences_Protos_ProtoId",
                table: "Absences");

            migrationBuilder.DropForeignKey(
                name: "FK_SuivisParReference_Users_UserMatricule",
                table: "SuivisParReference");

            migrationBuilder.DropIndex(
                name: "IX_SuivisParReference_UserMatricule",
                table: "SuivisParReference");

            migrationBuilder.DropIndex(
                name: "IX_Absences_ProtoId",
                table: "Absences");

            migrationBuilder.DropColumn(
                name: "UserMatricule",
                table: "SuivisParReference");

            migrationBuilder.DropColumn(
                name: "ProtoId",
                table: "Absences");

            migrationBuilder.AddColumn<int>(
                name: "Carte_NG",
                table: "SuivisParReference",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GoodPcb",
                table: "SuivisParReference",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateImport",
                table: "SuivisHoraires",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "GoodPcb",
                table: "SuivisHoraires",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Ligne",
                table: "SuivisHoraires",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PPM_Composant",
                table: "SuivisHoraires",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ImageBase64",
                table: "DefautsDetectesSerie",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AffectePar",
                table: "Absences",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NomExterne",
                table: "Absences",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Statut",
                table: "Absences",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "AuditFlash",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateAudit = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Annee = table.Column<int>(type: "int", nullable: false),
                    Semaine = table.Column<int>(type: "int", nullable: false),
                    Mois = table.Column<int>(type: "int", nullable: false),
                    Shift = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ligne = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Matricule = table.Column<int>(type: "int", nullable: false),
                    Doc1_1 = table.Column<bool>(type: "bit", nullable: true),
                    Doc1_2 = table.Column<bool>(type: "bit", nullable: true),
                    Doc1_3 = table.Column<bool>(type: "bit", nullable: true),
                    Doc1_4 = table.Column<bool>(type: "bit", nullable: true),
                    Doc1_5 = table.Column<bool>(type: "bit", nullable: true),
                    Doc1_6 = table.Column<bool>(type: "bit", nullable: true),
                    Doc1_7 = table.Column<bool>(type: "bit", nullable: true),
                    Qual2_1 = table.Column<bool>(type: "bit", nullable: true),
                    Qual2_2 = table.Column<bool>(type: "bit", nullable: true),
                    Qual2_3 = table.Column<bool>(type: "bit", nullable: true),
                    Mat3_1 = table.Column<bool>(type: "bit", nullable: true),
                    Mat3_2 = table.Column<bool>(type: "bit", nullable: true),
                    Mat3_3 = table.Column<bool>(type: "bit", nullable: true),
                    Mat3_4 = table.Column<bool>(type: "bit", nullable: true),
                    Mat3_5 = table.Column<bool>(type: "bit", nullable: true),
                    Mat3_6 = table.Column<bool>(type: "bit", nullable: true),
                    Mat3_7 = table.Column<bool>(type: "bit", nullable: true),
                    Mat3_8 = table.Column<bool>(type: "bit", nullable: true),
                    Mat3_9 = table.Column<bool>(type: "bit", nullable: true),
                    Secu4_1 = table.Column<bool>(type: "bit", nullable: true),
                    Secu4_2 = table.Column<bool>(type: "bit", nullable: true),
                    Secu4_3 = table.Column<bool>(type: "bit", nullable: true),
                    Secu4_4 = table.Column<bool>(type: "bit", nullable: true),
                    Secu4_5 = table.Column<bool>(type: "bit", nullable: true),
                    Secu4_6 = table.Column<bool>(type: "bit", nullable: true),
                    Qual5_1 = table.Column<bool>(type: "bit", nullable: true),
                    Qual5_2 = table.Column<bool>(type: "bit", nullable: true),
                    Qual5_3 = table.Column<bool>(type: "bit", nullable: true),
                    Qual5_4 = table.Column<bool>(type: "bit", nullable: true),
                    Qual5_5 = table.Column<bool>(type: "bit", nullable: true),
                    Qual5_6 = table.Column<bool>(type: "bit", nullable: true),
                    Qual5_7 = table.Column<bool>(type: "bit", nullable: true),
                    Qual5_8 = table.Column<bool>(type: "bit", nullable: true),
                    Qual5_9 = table.Column<bool>(type: "bit", nullable: true),
                    Qual5_10 = table.Column<bool>(type: "bit", nullable: true),
                    Esd6_1 = table.Column<bool>(type: "bit", nullable: true),
                    Esd6_2 = table.Column<bool>(type: "bit", nullable: true),
                    Esd6_3 = table.Column<bool>(type: "bit", nullable: true),
                    Esd6_4 = table.Column<bool>(type: "bit", nullable: true),
                    Moy7_1 = table.Column<bool>(type: "bit", nullable: true),
                    Moy7_2 = table.Column<bool>(type: "bit", nullable: true),
                    Moy7_3 = table.Column<bool>(type: "bit", nullable: true),
                    Moy7_4 = table.Column<bool>(type: "bit", nullable: true),
                    Moy7_5 = table.Column<bool>(type: "bit", nullable: true),
                    Cinq8_1 = table.Column<bool>(type: "bit", nullable: true),
                    Cinq8_2 = table.Column<bool>(type: "bit", nullable: true),
                    Cinq8_3 = table.Column<bool>(type: "bit", nullable: true),
                    Cinq8_4 = table.Column<bool>(type: "bit", nullable: true),
                    Cinq8_5 = table.Column<bool>(type: "bit", nullable: true),
                    Cinq8_6 = table.Column<bool>(type: "bit", nullable: true),
                    Cinq8_7 = table.Column<bool>(type: "bit", nullable: true),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditFlash", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditFlash_Users_Matricule",
                        column: x => x.Matricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BilanAuditFlashs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ligne = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateCalcul = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Score = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BilanAuditFlashs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CalculePpm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ligne = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateDebut = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Frequence = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuantiteNotOk = table.Column<int>(type: "int", nullable: false),
                    QuantiteProduite = table.Column<int>(type: "int", nullable: false),
                    PpmLigne = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    QuantiteNotOkTotale = table.Column<int>(type: "int", nullable: false),
                    QuantiteProduiteTotale = table.Column<int>(type: "int", nullable: false),
                    PpmGlobale = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Annee = table.Column<int>(type: "int", nullable: false),
                    Mois = table.Column<int>(type: "int", nullable: false),
                    Semaine = table.Column<int>(type: "int", nullable: false),
                    SuiviParReferenceId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalculePpm", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CalculePpm_SuivisParReference_SuiviParReferenceId",
                        column: x => x.SuiviParReferenceId,
                        principalTable: "SuivisParReference",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CalculePpmGlobal",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateDebut = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Frequence = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuantiteProduiteTotale = table.Column<int>(type: "int", nullable: false),
                    QuantiteNotOkTotale = table.Column<int>(type: "int", nullable: false),
                    PpmGlobale = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Annee = table.Column<int>(type: "int", nullable: false),
                    Mois = table.Column<int>(type: "int", nullable: false),
                    Semaine = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalculePpmGlobal", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FpyMensuel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ligne = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Annee = table.Column<int>(type: "int", nullable: false),
                    Mois = table.Column<int>(type: "int", nullable: false),
                    GoodPcb = table.Column<int>(type: "int", nullable: false),
                    TotalCartes = table.Column<int>(type: "int", nullable: false),
                    Fpy = table.Column<decimal>(type: "decimal(18,3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FpyMensuel", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GestionProduits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReferanceCartes = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GestionProduits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RebutAnnuel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Annee = table.Column<int>(type: "int", nullable: false),
                    Semaine = table.Column<int>(type: "int", nullable: false),
                    Mois = table.Column<int>(type: "int", nullable: false),
                    ValeurRebutEuros = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    ValeurCaEuros = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    TauxRebutPourcent = table.Column<decimal>(type: "decimal(5,3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RebutAnnuel", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TopDefauts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Annee = table.Column<int>(type: "int", nullable: false),
                    Mois = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Top1Defaut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuantiteTop1Defaut = table.Column<int>(type: "int", nullable: false),
                    Top2Defaut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuantiteTop2Defaut = table.Column<int>(type: "int", nullable: false),
                    Top3Defaut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuantiteTop3Defaut = table.Column<int>(type: "int", nullable: false),
                    Top4Defaut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuantiteTop4Defaut = table.Column<int>(type: "int", nullable: false),
                    Top5Defaut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuantiteTop5Defaut = table.Column<int>(type: "int", nullable: false),
                    Top1Reference = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuantiteTop1Reference = table.Column<int>(type: "int", nullable: false),
                    Top2Reference = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuantiteTop2Reference = table.Column<int>(type: "int", nullable: false),
                    Top3Reference = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuantiteTop3Reference = table.Column<int>(type: "int", nullable: false),
                    Top4Reference = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuantiteTop4Reference = table.Column<int>(type: "int", nullable: false),
                    Top5Reference = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuantiteTop5Reference = table.Column<int>(type: "int", nullable: false),
                    DateGeneration = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopDefauts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActionCorrectiveAudit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuestionId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AuditFlashId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActionCorrectiveAudit", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActionCorrectiveAudit_AuditFlash_AuditFlashId",
                        column: x => x.AuditFlashId,
                        principalTable: "AuditFlash",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReferenceAssociee",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ref = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PartNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GestionProduitsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferenceAssociee", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReferenceAssociee_GestionProduits_GestionProduitsId",
                        column: x => x.GestionProduitsId,
                        principalTable: "GestionProduits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SuivisParReference_Matricule",
                table: "SuivisParReference",
                column: "Matricule");

            migrationBuilder.CreateIndex(
                name: "IX_ActionCorrectiveAudit_AuditFlashId",
                table: "ActionCorrectiveAudit",
                column: "AuditFlashId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditFlash_Matricule",
                table: "AuditFlash",
                column: "Matricule");

            migrationBuilder.CreateIndex(
                name: "IX_CalculePpm_SuiviParReferenceId",
                table: "CalculePpm",
                column: "SuiviParReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceAssociee_GestionProduitsId",
                table: "ReferenceAssociee",
                column: "GestionProduitsId");

            migrationBuilder.AddForeignKey(
                name: "FK_SuivisParReference_Users_Matricule",
                table: "SuivisParReference",
                column: "Matricule",
                principalTable: "Users",
                principalColumn: "Matricule",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SuivisParReference_Users_Matricule",
                table: "SuivisParReference");

            migrationBuilder.DropTable(
                name: "ActionCorrectiveAudit");

            migrationBuilder.DropTable(
                name: "BilanAuditFlashs");

            migrationBuilder.DropTable(
                name: "CalculePpm");

            migrationBuilder.DropTable(
                name: "CalculePpmGlobal");

            migrationBuilder.DropTable(
                name: "FpyMensuel");

            migrationBuilder.DropTable(
                name: "RebutAnnuel");

            migrationBuilder.DropTable(
                name: "ReferenceAssociee");

            migrationBuilder.DropTable(
                name: "TopDefauts");

            migrationBuilder.DropTable(
                name: "AuditFlash");

            migrationBuilder.DropTable(
                name: "GestionProduits");

            migrationBuilder.DropIndex(
                name: "IX_SuivisParReference_Matricule",
                table: "SuivisParReference");

            migrationBuilder.DropColumn(
                name: "Carte_NG",
                table: "SuivisParReference");

            migrationBuilder.DropColumn(
                name: "GoodPcb",
                table: "SuivisParReference");

            migrationBuilder.DropColumn(
                name: "DateImport",
                table: "SuivisHoraires");

            migrationBuilder.DropColumn(
                name: "GoodPcb",
                table: "SuivisHoraires");

            migrationBuilder.DropColumn(
                name: "Ligne",
                table: "SuivisHoraires");

            migrationBuilder.DropColumn(
                name: "PPM_Composant",
                table: "SuivisHoraires");

            migrationBuilder.DropColumn(
                name: "ImageBase64",
                table: "DefautsDetectesSerie");

            migrationBuilder.DropColumn(
                name: "AffectePar",
                table: "Absences");

            migrationBuilder.DropColumn(
                name: "NomExterne",
                table: "Absences");

            migrationBuilder.DropColumn(
                name: "Statut",
                table: "Absences");

            migrationBuilder.AddColumn<int>(
                name: "UserMatricule",
                table: "SuivisParReference",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProtoId",
                table: "Absences",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SuivisParReference_UserMatricule",
                table: "SuivisParReference",
                column: "UserMatricule");

            migrationBuilder.CreateIndex(
                name: "IX_Absences_ProtoId",
                table: "Absences",
                column: "ProtoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Absences_Protos_ProtoId",
                table: "Absences",
                column: "ProtoId",
                principalTable: "Protos",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SuivisParReference_Users_UserMatricule",
                table: "SuivisParReference",
                column: "UserMatricule",
                principalTable: "Users",
                principalColumn: "Matricule");
        }
    }
}
