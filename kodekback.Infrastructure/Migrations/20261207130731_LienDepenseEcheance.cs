using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace kodekback.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class LienDepenseEcheance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Libelle",
                table: "Revenus",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Nom",
                table: "Echeances",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "Depenses",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<int>(
                name: "EcheanceId",
                table: "Depenses",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Depenses_EcheanceId",
                table: "Depenses",
                column: "EcheanceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Depenses_Echeances_EcheanceId",
                table: "Depenses",
                column: "EcheanceId",
                principalTable: "Echeances",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Depenses_Echeances_EcheanceId",
                table: "Depenses");

            migrationBuilder.DropIndex(
                name: "IX_Depenses_EcheanceId",
                table: "Depenses");

            migrationBuilder.DropColumn(
                name: "EcheanceId",
                table: "Depenses");

            migrationBuilder.AlterColumn<string>(
                name: "Libelle",
                table: "Revenus",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Nom",
                table: "Echeances",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "Depenses",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);
        }
    }
}
