using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Examen.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEntitiesAndAddNewEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TableName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EntityKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResumeModifications = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserMatricule = table.Column<int>(type: "int", nullable: false),
                    DateModification = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pdcas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DatePdca = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RefProduit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserMatricule = table.Column<int>(type: "int", nullable: false),
                    Probleme = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cause = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateDeclaration = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Delais = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstResolue = table.Column<bool>(type: "bit", nullable: false),
                    ResponsablesNoms = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Etape = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pdcas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SuivisParReference",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReferanceCartes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ligne = table.Column<int>(type: "int", nullable: false),
                    CartesKO = table.Column<int>(type: "int", nullable: false),
                    TotalProduit = table.Column<int>(type: "int", nullable: false),
                    PPM = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    FPY = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    DateImport = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NomFichier = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Matricule = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuivisParReference", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Matricule = table.Column<int>(type: "int", nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HeurCx = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MotDePasse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Matricule);
                });

            migrationBuilder.CreateTable(
                name: "DefautsDetectesSerie",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SuiviParReferenceId = table.Column<int>(type: "int", nullable: false),
                    ReferanceCartes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefComposant = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Typologie = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantite = table.Column<int>(type: "int", nullable: false),
                    HeureDetection = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PartNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumIntervention = table.Column<int>(type: "int", nullable: false),
                    ActionPilote = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Commentaire = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DefautsDetectesSerie", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DefautsDetectesSerie_SuivisParReference_SuiviParReferenceId",
                        column: x => x.SuiviParReferenceId,
                        principalTable: "SuivisParReference",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DerogationsSerie",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    Objet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SuiviParReferenceId = table.Column<int>(type: "int", nullable: false),
                    Matricule = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DerogationsSerie", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DerogationsSerie_SuivisParReference_SuiviParReferenceId",
                        column: x => x.SuiviParReferenceId,
                        principalTable: "SuivisParReference",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SuivisHoraires",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeureDebut = table.Column<TimeSpan>(type: "time", nullable: false),
                    HeureFin = table.Column<TimeSpan>(type: "time", nullable: false),
                    Quantite = table.Column<int>(type: "int", nullable: false),
                    Defauts = table.Column<int>(type: "int", nullable: false),
                    PPM = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    FPY = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    SuiviParReferenceId = table.Column<int>(type: "int", nullable: false),
                    ReferanceCartes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuivisHoraires", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SuivisHoraires_SuivisParReference_SuiviParReferenceId",
                        column: x => x.SuiviParReferenceId,
                        principalTable: "SuivisParReference",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Dek",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateDek = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Caisson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefCreme = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Pouchoir = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Force_racle_avant = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Force_racle_arriere = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Vitesse_racle_avant = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Vitesse_racle_arrier = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Vitesse_demoulage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserMatricule = table.Column<int>(type: "int", nullable: false),
                    RefProduit = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dek", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dek_Users_UserMatricule",
                        column: x => x.UserMatricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Fais",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateFAI = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EtatCarte = table.Column<bool>(type: "bit", nullable: false),
                    RefProduit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserMatricule = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fais", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Fais_Users_UserMatricule",
                        column: x => x.UserMatricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Fours",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateFour = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Vitesse = table.Column<float>(type: "real", nullable: false),
                    Nom_de_profil = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Zone1 = table.Column<float>(type: "real", nullable: false),
                    Zone2 = table.Column<float>(type: "real", nullable: false),
                    Zone3 = table.Column<float>(type: "real", nullable: false),
                    Zone4 = table.Column<float>(type: "real", nullable: false),
                    Zone5 = table.Column<float>(type: "real", nullable: false),
                    Zone6 = table.Column<float>(type: "real", nullable: false),
                    Zone7 = table.Column<float>(type: "real", nullable: false),
                    Zone8 = table.Column<float>(type: "real", nullable: false),
                    Zone9 = table.Column<float>(type: "real", nullable: false),
                    Zone10 = table.Column<float>(type: "real", nullable: false),
                    UserMatricule = table.Column<int>(type: "int", nullable: false),
                    RefProduit = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fours", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Fours_Users_UserMatricule",
                        column: x => x.UserMatricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KPIs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RefProduit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateMesure = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CartesProduites = table.Column<int>(type: "int", nullable: false),
                    CartesControlees = table.Column<int>(type: "int", nullable: false),
                    CartesEnDefaut = table.Column<int>(type: "int", nullable: false),
                    PpmComposant = table.Column<int>(type: "int", nullable: false),
                    Ppm = table.Column<int>(type: "int", nullable: false),
                    Fpy = table.Column<double>(type: "float", nullable: false),
                    Yield = table.Column<double>(type: "float", nullable: false),
                    UserMatricule = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KPIs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KPIs_Users_UserMatricule",
                        column: x => x.UserMatricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Lasers",
                columns: table => new
                {
                    Contenue = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DateLaser = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Horaire = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ImageBase64 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserMatricule = table.Column<int>(type: "int", nullable: false),
                    RefProduit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CodeArticle = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lasers", x => x.Contenue);
                    table.ForeignKey(
                        name: "FK_Lasers_Users_UserMatricule",
                        column: x => x.UserMatricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MachineDePoses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Horaire = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tracabilite = table.Column<bool>(type: "bit", nullable: false),
                    UserMatricule = table.Column<int>(type: "int", nullable: false),
                    RefProduit = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MachineDePoses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MachineDePoses_Users_UserMatricule",
                        column: x => x.UserMatricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Preseries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RefProduit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Client = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PCB = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LigneProduction = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LigneProductionCms = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateMigration = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserMatricule = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Preseries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Preseries_Users_UserMatricule",
                        column: x => x.UserMatricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Protos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RefProduit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LigneProduction = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LigneProductionCms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Client = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PCB = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reunion = table.Column<bool>(type: "bit", nullable: false),
                    Commentaire = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ValidationNomenclature = table.Column<bool>(type: "bit", nullable: false),
                    ContenueLaser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Statut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserMatricule = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Protos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Protos_Users_UserMatricule",
                        column: x => x.UserMatricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Rxs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateRx = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Etat = table.Column<bool>(type: "bit", nullable: false),
                    UserMatricule = table.Column<int>(type: "int", nullable: false),
                    RefProduit = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rxs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rxs_Users_UserMatricule",
                        column: x => x.UserMatricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Spis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    heur = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Etat_Carte = table.Column<bool>(type: "bit", nullable: false),
                    Tracabilite = table.Column<bool>(type: "bit", nullable: false),
                    UserMatricule = table.Column<int>(type: "int", nullable: false),
                    RefProduit = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Spis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Spis_Users_UserMatricule",
                        column: x => x.UserMatricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "verificationCartes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserMatricule = table.Column<int>(type: "int", nullable: false),
                    ImageBase64 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateImage = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RefProduit = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_verificationCartes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_verificationCartes_Users_UserMatricule",
                        column: x => x.UserMatricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "vpps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodeArticle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateVpp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Commentaire = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Valeur_mesure = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Test = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserMatricule = table.Column<int>(type: "int", nullable: false),
                    RefProduit = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vpps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_vpps_Users_UserMatricule",
                        column: x => x.UserMatricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DefautFai",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RepereTopo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Defaut = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FaiId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DefautFai", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DefautFai_Fais_FaiId",
                        column: x => x.FaiId,
                        principalTable: "Fais",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Absences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserMatricule = table.Column<int>(type: "int", nullable: false),
                    RefProduit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstPresent = table.Column<bool>(type: "bit", nullable: false),
                    Motif = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProtoId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Absences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Absences_Protos_ProtoId",
                        column: x => x.ProtoId,
                        principalTable: "Protos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Absences_Users_UserMatricule",
                        column: x => x.UserMatricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Aois",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateAoi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Carte_model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tracabilite = table.Column<bool>(type: "bit", nullable: false),
                    Prog_valide = table.Column<bool>(type: "bit", nullable: false),
                    UserMatricule = table.Column<int>(type: "int", nullable: false),
                    RefProduit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProtoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aois", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Aois_Protos_ProtoId",
                        column: x => x.ProtoId,
                        principalTable: "Protos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Aois_Users_UserMatricule",
                        column: x => x.UserMatricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DefautsDetectes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeclareDefaut = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RepereTopo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Quantite = table.Column<int>(type: "int", nullable: false),
                    Typologie = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Commentaire = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserMatricule = table.Column<int>(type: "int", nullable: false),
                    RefProduit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProtoId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DefautsDetectes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DefautsDetectes_Protos_ProtoId",
                        column: x => x.ProtoId,
                        principalTable: "Protos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DefautsDetectes_Users_UserMatricule",
                        column: x => x.UserMatricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Derogations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DerogationReference = table.Column<int>(type: "int", nullable: true),
                    DerogationSujet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DerogationFichierPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateDerogation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RefProduit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Etape = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserMatricule = table.Column<int>(type: "int", nullable: false),
                    ProtoId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Derogations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Derogations_Protos_ProtoId",
                        column: x => x.ProtoId,
                        principalTable: "Protos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Derogations_Users_UserMatricule",
                        column: x => x.UserMatricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProtoUserAffectation",
                columns: table => new
                {
                    ProtosAffectesId = table.Column<int>(type: "int", nullable: false),
                    UtilisateursAffectesMatricule = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProtoUserAffectation", x => new { x.ProtosAffectesId, x.UtilisateursAffectesMatricule });
                    table.ForeignKey(
                        name: "FK_ProtoUserAffectation_Protos_ProtosAffectesId",
                        column: x => x.ProtosAffectesId,
                        principalTable: "Protos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProtoUserAffectation_Users_UtilisateursAffectesMatricule",
                        column: x => x.UtilisateursAffectesMatricule,
                        principalTable: "Users",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RxDefaut",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RepereTopo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Defaut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RxId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RxDefaut", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RxDefaut_Rxs_RxId",
                        column: x => x.RxId,
                        principalTable: "Rxs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DefautAois",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Repere_Topo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstDetecte = table.Column<bool>(type: "bit", nullable: false),
                    Defaut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Position = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AoiId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DefautAois", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DefautAois_Aois_AoiId",
                        column: x => x.AoiId,
                        principalTable: "Aois",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Absences_ProtoId",
                table: "Absences",
                column: "ProtoId");

            migrationBuilder.CreateIndex(
                name: "IX_Absences_UserMatricule",
                table: "Absences",
                column: "UserMatricule");

            migrationBuilder.CreateIndex(
                name: "IX_Aois_ProtoId",
                table: "Aois",
                column: "ProtoId");

            migrationBuilder.CreateIndex(
                name: "IX_Aois_UserMatricule",
                table: "Aois",
                column: "UserMatricule");

            migrationBuilder.CreateIndex(
                name: "IX_DefautAois_AoiId",
                table: "DefautAois",
                column: "AoiId");

            migrationBuilder.CreateIndex(
                name: "IX_DefautFai_FaiId",
                table: "DefautFai",
                column: "FaiId");

            migrationBuilder.CreateIndex(
                name: "IX_DefautsDetectes_ProtoId",
                table: "DefautsDetectes",
                column: "ProtoId");

            migrationBuilder.CreateIndex(
                name: "IX_DefautsDetectes_UserMatricule",
                table: "DefautsDetectes",
                column: "UserMatricule");

            migrationBuilder.CreateIndex(
                name: "IX_DefautsDetectesSerie_SuiviParReferenceId",
                table: "DefautsDetectesSerie",
                column: "SuiviParReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_Dek_UserMatricule",
                table: "Dek",
                column: "UserMatricule");

            migrationBuilder.CreateIndex(
                name: "IX_Derogations_ProtoId",
                table: "Derogations",
                column: "ProtoId");

            migrationBuilder.CreateIndex(
                name: "IX_Derogations_UserMatricule",
                table: "Derogations",
                column: "UserMatricule");

            migrationBuilder.CreateIndex(
                name: "IX_DerogationsSerie_SuiviParReferenceId",
                table: "DerogationsSerie",
                column: "SuiviParReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_Fais_UserMatricule",
                table: "Fais",
                column: "UserMatricule");

            migrationBuilder.CreateIndex(
                name: "IX_Fours_UserMatricule",
                table: "Fours",
                column: "UserMatricule");

            migrationBuilder.CreateIndex(
                name: "IX_KPIs_UserMatricule",
                table: "KPIs",
                column: "UserMatricule");

            migrationBuilder.CreateIndex(
                name: "IX_Lasers_UserMatricule",
                table: "Lasers",
                column: "UserMatricule");

            migrationBuilder.CreateIndex(
                name: "IX_MachineDePoses_UserMatricule",
                table: "MachineDePoses",
                column: "UserMatricule");

            migrationBuilder.CreateIndex(
                name: "IX_Preseries_UserMatricule",
                table: "Preseries",
                column: "UserMatricule");

            migrationBuilder.CreateIndex(
                name: "IX_Protos_UserMatricule",
                table: "Protos",
                column: "UserMatricule");

            migrationBuilder.CreateIndex(
                name: "IX_ProtoUserAffectation_UtilisateursAffectesMatricule",
                table: "ProtoUserAffectation",
                column: "UtilisateursAffectesMatricule");

            migrationBuilder.CreateIndex(
                name: "IX_RxDefaut_RxId",
                table: "RxDefaut",
                column: "RxId");

            migrationBuilder.CreateIndex(
                name: "IX_Rxs_UserMatricule",
                table: "Rxs",
                column: "UserMatricule");

            migrationBuilder.CreateIndex(
                name: "IX_Spis_UserMatricule",
                table: "Spis",
                column: "UserMatricule");

            migrationBuilder.CreateIndex(
                name: "IX_SuivisHoraires_SuiviParReferenceId",
                table: "SuivisHoraires",
                column: "SuiviParReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_verificationCartes_UserMatricule",
                table: "verificationCartes",
                column: "UserMatricule");

            migrationBuilder.CreateIndex(
                name: "IX_vpps_UserMatricule",
                table: "vpps",
                column: "UserMatricule");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Absences");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "DefautAois");

            migrationBuilder.DropTable(
                name: "DefautFai");

            migrationBuilder.DropTable(
                name: "DefautsDetectes");

            migrationBuilder.DropTable(
                name: "DefautsDetectesSerie");

            migrationBuilder.DropTable(
                name: "Dek");

            migrationBuilder.DropTable(
                name: "Derogations");

            migrationBuilder.DropTable(
                name: "DerogationsSerie");

            migrationBuilder.DropTable(
                name: "Fours");

            migrationBuilder.DropTable(
                name: "KPIs");

            migrationBuilder.DropTable(
                name: "Lasers");

            migrationBuilder.DropTable(
                name: "MachineDePoses");

            migrationBuilder.DropTable(
                name: "Pdcas");

            migrationBuilder.DropTable(
                name: "Preseries");

            migrationBuilder.DropTable(
                name: "ProtoUserAffectation");

            migrationBuilder.DropTable(
                name: "RxDefaut");

            migrationBuilder.DropTable(
                name: "Spis");

            migrationBuilder.DropTable(
                name: "SuivisHoraires");

            migrationBuilder.DropTable(
                name: "verificationCartes");

            migrationBuilder.DropTable(
                name: "vpps");

            migrationBuilder.DropTable(
                name: "Aois");

            migrationBuilder.DropTable(
                name: "Fais");

            migrationBuilder.DropTable(
                name: "Rxs");

            migrationBuilder.DropTable(
                name: "SuivisParReference");

            migrationBuilder.DropTable(
                name: "Protos");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
