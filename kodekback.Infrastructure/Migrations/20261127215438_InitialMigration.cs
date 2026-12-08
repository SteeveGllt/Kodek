using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace kodekback.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Utilisateurs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    MotDePasseHash = table.Column<string>(type: "text", nullable: false),
                    Prenom = table.Column<string>(type: "text", nullable: false),
                    CouleurTheme = table.Column<string>(type: "text", nullable: false),
                    ModeTheme = table.Column<string>(type: "text", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilisateurs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BudgetsMensuels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Mois = table.Column<int>(type: "integer", nullable: false),
                    Annee = table.Column<int>(type: "integer", nullable: false),
                    RevenuPrevu = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    UtilisateurId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BudgetsMensuels", x => x.Id);
                    table.CheckConstraint("CK_BudgetMensuel_Mois", "\"Mois\" BETWEEN 1 AND 12");
                    table.ForeignKey(
                        name: "FK_BudgetsMensuels_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comptes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nom = table.Column<string>(type: "text", nullable: false),
                    TypeCompte = table.Column<string>(type: "text", nullable: false),
                    SoldeInitial = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Couleur = table.Column<string>(type: "text", nullable: false),
                    UtilisateurId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comptes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comptes_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Enveloppes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nom = table.Column<string>(type: "text", nullable: false),
                    TypeEnveloppe = table.Column<string>(type: "text", nullable: false),
                    BudgetDefaut = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Couleur = table.Column<string>(type: "text", nullable: false),
                    Icone = table.Column<string>(type: "text", nullable: false),
                    Ordre = table.Column<int>(type: "integer", nullable: false),
                    Archivee = table.Column<bool>(type: "boolean", nullable: false),
                    CompteId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enveloppes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Enveloppes_Comptes_CompteId",
                        column: x => x.CompteId,
                        principalTable: "Comptes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Revenus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Libelle = table.Column<string>(type: "text", nullable: false),
                    Montant = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompteId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Revenus", x => x.Id);
                    table.CheckConstraint("CK_Revenu_Montant", "\"Montant\" > 0");
                    table.ForeignKey(
                        name: "FK_Revenus_Comptes_CompteId",
                        column: x => x.CompteId,
                        principalTable: "Comptes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Virements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Montant = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompteSourceId = table.Column<int>(type: "integer", nullable: false),
                    CompteDestinationId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Virements", x => x.Id);
                    table.CheckConstraint("CK_Virement_Comptes", "\"CompteSourceId\" <> \"CompteDestinationId\"");
                    table.CheckConstraint("CK_Virement_Montant", "\"Montant\" > 0");
                    table.ForeignKey(
                        name: "FK_Virements_Comptes_CompteDestinationId",
                        column: x => x.CompteDestinationId,
                        principalTable: "Comptes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Virements_Comptes_CompteSourceId",
                        column: x => x.CompteSourceId,
                        principalTable: "Comptes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Allocations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Montant = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    BudgetMensuelId = table.Column<int>(type: "integer", nullable: false),
                    EnveloppeId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Allocations", x => x.Id);
                    table.CheckConstraint("CK_Allocation_Montant", "\"Montant\" >= 0");
                    table.ForeignKey(
                        name: "FK_Allocations_BudgetsMensuels_BudgetMensuelId",
                        column: x => x.BudgetMensuelId,
                        principalTable: "BudgetsMensuels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Allocations_Enveloppes_EnveloppeId",
                        column: x => x.EnveloppeId,
                        principalTable: "Enveloppes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Depenses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Montant = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Note = table.Column<string>(type: "text", nullable: false),
                    EnveloppeId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Depenses", x => x.Id);
                    table.CheckConstraint("CK_Depense_Montant", "\"Montant\" > 0");
                    table.ForeignKey(
                        name: "FK_Depenses_Enveloppes_EnveloppeId",
                        column: x => x.EnveloppeId,
                        principalTable: "Enveloppes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Echeances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nom = table.Column<string>(type: "text", nullable: false),
                    Montant = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    JourDuMois = table.Column<int>(type: "integer", nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    EnveloppeId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Echeances", x => x.Id);
                    table.CheckConstraint("CK_Echeance_JourDuMois", "\"JourDuMois\" BETWEEN 1 AND 31");
                    table.CheckConstraint("CK_Echeance_Montant", "\"Montant\" > 0");
                    table.ForeignKey(
                        name: "FK_Echeances_Enveloppes_EnveloppeId",
                        column: x => x.EnveloppeId,
                        principalTable: "Enveloppes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Transferts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Montant = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EnveloppeSourceId = table.Column<int>(type: "integer", nullable: false),
                    EnveloppeDestinationId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transferts", x => x.Id);
                    table.CheckConstraint("CK_Transfert_Enveloppes", "\"EnveloppeSourceId\" <> \"EnveloppeDestinationId\"");
                    table.CheckConstraint("CK_Transfert_Montant", "\"Montant\" > 0");
                    table.ForeignKey(
                        name: "FK_Transferts_Enveloppes_EnveloppeDestinationId",
                        column: x => x.EnveloppeDestinationId,
                        principalTable: "Enveloppes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transferts_Enveloppes_EnveloppeSourceId",
                        column: x => x.EnveloppeSourceId,
                        principalTable: "Enveloppes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Allocations_BudgetMensuelId_EnveloppeId",
                table: "Allocations",
                columns: new[] { "BudgetMensuelId", "EnveloppeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Allocations_EnveloppeId",
                table: "Allocations",
                column: "EnveloppeId");

            migrationBuilder.CreateIndex(
                name: "IX_BudgetsMensuels_UtilisateurId_Annee_Mois",
                table: "BudgetsMensuels",
                columns: new[] { "UtilisateurId", "Annee", "Mois" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Comptes_UtilisateurId",
                table: "Comptes",
                column: "UtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_Depenses_EnveloppeId",
                table: "Depenses",
                column: "EnveloppeId");

            migrationBuilder.CreateIndex(
                name: "IX_Echeances_EnveloppeId",
                table: "Echeances",
                column: "EnveloppeId");

            migrationBuilder.CreateIndex(
                name: "IX_Enveloppes_CompteId",
                table: "Enveloppes",
                column: "CompteId");

            migrationBuilder.CreateIndex(
                name: "IX_Revenus_CompteId",
                table: "Revenus",
                column: "CompteId");

            migrationBuilder.CreateIndex(
                name: "IX_Transferts_EnveloppeDestinationId",
                table: "Transferts",
                column: "EnveloppeDestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_Transferts_EnveloppeSourceId",
                table: "Transferts",
                column: "EnveloppeSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Utilisateurs_Email",
                table: "Utilisateurs",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Virements_CompteDestinationId",
                table: "Virements",
                column: "CompteDestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_Virements_CompteSourceId",
                table: "Virements",
                column: "CompteSourceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Allocations");

            migrationBuilder.DropTable(
                name: "Depenses");

            migrationBuilder.DropTable(
                name: "Echeances");

            migrationBuilder.DropTable(
                name: "Revenus");

            migrationBuilder.DropTable(
                name: "Transferts");

            migrationBuilder.DropTable(
                name: "Virements");

            migrationBuilder.DropTable(
                name: "BudgetsMensuels");

            migrationBuilder.DropTable(
                name: "Enveloppes");

            migrationBuilder.DropTable(
                name: "Comptes");

            migrationBuilder.DropTable(
                name: "Utilisateurs");
        }
    }
}
