using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FK : Migration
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
                name: "FK_MealInDays_Meals_MealEveningId",
                table: "MealInDays",
                column: "MealEveningId",
                principalTable: "Meals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MealInDays_Meals_MealId",
                table: "MealInDays",
                column: "MealId",
                principalTable: "Meals",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MealInDays_Meals_MealNoonId",
                table: "MealInDays",
                column: "MealNoonId",
                principalTable: "Meals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MealInDays_Meals_MealEveningId",
                table: "MealInDays");

            migrationBuilder.DropForeignKey(
                name: "FK_MealInDays_Meals_MealId",
                table: "MealInDays");

            migrationBuilder.DropForeignKey(
                name: "FK_MealInDays_Meals_MealNoonId",
                table: "MealInDays");

            migrationBuilder.DropIndex(
                name: "IX_MealInDays_MealId",
                table: "MealInDays");

            migrationBuilder.DropColumn(
                name: "MealId",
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
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MealInDays_Meals_MealNoonId",
                table: "MealInDays",
                column: "MealNoonId",
                principalTable: "Meals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
