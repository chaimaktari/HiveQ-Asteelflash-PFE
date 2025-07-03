using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Examen.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class upddateTableSuivieParReferanceDeletHeur : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HeureDebut",
                table: "SuivisParReference");

            migrationBuilder.DropColumn(
                name: "HeureFin",
                table: "SuivisParReference");

            migrationBuilder.DropColumn(
                name: "Rebut",
                table: "SuivisParReference");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<TimeSpan>(
                name: "HeureDebut",
                table: "SuivisParReference",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddColumn<TimeSpan>(
                name: "HeureFin",
                table: "SuivisParReference",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddColumn<int>(
                name: "Rebut",
                table: "SuivisParReference",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
