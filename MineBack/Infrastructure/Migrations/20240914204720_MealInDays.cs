using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MealInDays : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MealInDays",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MealIdNoonId = table.Column<int>(type: "int", nullable: true),
                    MealIdEveningId = table.Column<int>(type: "int", nullable: true),
                    Day = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsLock = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MealInDays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MealInDays_Meals_MealIdEveningId",
                        column: x => x.MealIdEveningId,
                        principalTable: "Meals",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MealInDays_Meals_MealIdNoonId",
                        column: x => x.MealIdNoonId,
                        principalTable: "Meals",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_MealInDays_MealIdEveningId",
                table: "MealInDays",
                column: "MealIdEveningId");

            migrationBuilder.CreateIndex(
                name: "IX_MealInDays_MealIdNoonId",
                table: "MealInDays",
                column: "MealIdNoonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MealInDays");
        }
    }
}
