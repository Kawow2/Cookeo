using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveMealIdInMealInDay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MealInDays_Meals_MealId",
                table: "MealInDays");

            migrationBuilder.DropIndex(
                name: "IX_MealInDays_MealId",
                table: "MealInDays");

            migrationBuilder.DropColumn(
                name: "MealId",
                table: "MealInDays");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MealId",
                table: "MealInDays",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MealInDays_MealId",
                table: "MealInDays",
                column: "MealId");

            migrationBuilder.AddForeignKey(
                name: "FK_MealInDays_Meals_MealId",
                table: "MealInDays",
                column: "MealId",
                principalTable: "Meals",
                principalColumn: "Id");
        }
    }
}
