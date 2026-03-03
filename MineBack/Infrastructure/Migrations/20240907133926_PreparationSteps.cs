using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PreparationSteps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MealPreparationSteps_Meals_MealId",
                table: "MealPreparationSteps");

            migrationBuilder.AlterColumn<int>(
                name: "MealId",
                table: "MealPreparationSteps",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MealPreparationSteps_Meals_MealId",
                table: "MealPreparationSteps",
                column: "MealId",
                principalTable: "Meals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MealPreparationSteps_Meals_MealId",
                table: "MealPreparationSteps");

            migrationBuilder.AlterColumn<int>(
                name: "MealId",
                table: "MealPreparationSteps",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_MealPreparationSteps_Meals_MealId",
                table: "MealPreparationSteps",
                column: "MealId",
                principalTable: "Meals",
                principalColumn: "Id");
        }
    }
}
