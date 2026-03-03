using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MealInDays_Meals_MealIdEveningId",
                table: "MealInDays");

            migrationBuilder.DropForeignKey(
                name: "FK_MealInDays_Meals_MealIdNoonId",
                table: "MealInDays");

            migrationBuilder.RenameColumn(
                name: "MealIdNoonId",
                table: "MealInDays",
                newName: "MealNoonId");

            migrationBuilder.RenameColumn(
                name: "MealIdEveningId",
                table: "MealInDays",
                newName: "MealEveningId");

            migrationBuilder.RenameIndex(
                name: "IX_MealInDays_MealIdNoonId",
                table: "MealInDays",
                newName: "IX_MealInDays_MealNoonId");

            migrationBuilder.RenameIndex(
                name: "IX_MealInDays_MealIdEveningId",
                table: "MealInDays",
                newName: "IX_MealInDays_MealEveningId");

            migrationBuilder.AddForeignKey(
                name: "FK_MealInDays_Meals_MealEveningId",
                table: "MealInDays",
                column: "MealEveningId",
                principalTable: "Meals",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MealInDays_Meals_MealNoonId",
                table: "MealInDays",
                column: "MealNoonId",
                principalTable: "Meals",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MealInDays_Meals_MealEveningId",
                table: "MealInDays");

            migrationBuilder.DropForeignKey(
                name: "FK_MealInDays_Meals_MealNoonId",
                table: "MealInDays");

            migrationBuilder.RenameColumn(
                name: "MealNoonId",
                table: "MealInDays",
                newName: "MealIdNoonId");

            migrationBuilder.RenameColumn(
                name: "MealEveningId",
                table: "MealInDays",
                newName: "MealIdEveningId");

            migrationBuilder.RenameIndex(
                name: "IX_MealInDays_MealNoonId",
                table: "MealInDays",
                newName: "IX_MealInDays_MealIdNoonId");

            migrationBuilder.RenameIndex(
                name: "IX_MealInDays_MealEveningId",
                table: "MealInDays",
                newName: "IX_MealInDays_MealIdEveningId");

            migrationBuilder.AddForeignKey(
                name: "FK_MealInDays_Meals_MealIdEveningId",
                table: "MealInDays",
                column: "MealIdEveningId",
                principalTable: "Meals",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MealInDays_Meals_MealIdNoonId",
                table: "MealInDays",
                column: "MealIdNoonId",
                principalTable: "Meals",
                principalColumn: "Id");
        }
    }
}
