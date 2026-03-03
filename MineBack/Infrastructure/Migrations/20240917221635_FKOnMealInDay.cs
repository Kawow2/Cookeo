using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FKOnMealInDay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MealInDays_Meals_MealEveningId",
                table: "MealInDays");

            migrationBuilder.DropForeignKey(
                name: "FK_MealInDays_Meals_MealNoonId",
                table: "MealInDays");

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

            migrationBuilder.AddForeignKey(
                name: "FK_MealInDays_Meals_MealEveningId",
                table: "MealInDays",
                column: "MealEveningId",
                principalTable: "Meals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MealInDays_Meals_MealNoonId",
                table: "MealInDays",
                column: "MealNoonId",
                principalTable: "Meals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
