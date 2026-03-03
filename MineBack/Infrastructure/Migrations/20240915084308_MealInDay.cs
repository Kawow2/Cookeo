using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MealInDay : Migration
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

            migrationBuilder.AlterColumn<int>(
                name: "MealNoonId",
                table: "MealInDays",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "MealEveningId",
                table: "MealInDays",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MealInDays_Meals_MealEveningId",
                table: "MealInDays",
                column: "MealEveningId",
                principalTable: "Meals",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_MealInDays_Meals_MealNoonId",
                table: "MealInDays",
                column: "MealNoonId",
                principalTable: "Meals",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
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

            migrationBuilder.AlterColumn<int>(
                name: "MealNoonId",
                table: "MealInDays",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "MealEveningId",
                table: "MealInDays",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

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
    }
}
