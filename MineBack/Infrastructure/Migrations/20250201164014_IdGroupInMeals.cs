using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IdGroupInMeals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MealInDays_Groups_GroupId",
                table: "MealInDays");

            migrationBuilder.DropForeignKey(
                name: "FK_Meals_Groups_GroupId",
                table: "Meals");

            migrationBuilder.DropIndex(
                name: "IX_Meals_GroupId",
                table: "Meals");

            migrationBuilder.DropIndex(
                name: "IX_MealInDays_GroupId",
                table: "MealInDays");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "Meals");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "MealInDays");

            migrationBuilder.CreateIndex(
                name: "IX_Meals_IdGroup",
                table: "Meals",
                column: "IdGroup");

            migrationBuilder.CreateIndex(
                name: "IX_MealInDays_IdGroup",
                table: "MealInDays",
                column: "IdGroup");

            migrationBuilder.AddForeignKey(
                name: "FK_MealInDays_Groups_IdGroup",
                table: "MealInDays",
                column: "IdGroup",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Meals_Groups_IdGroup",
                table: "Meals",
                column: "IdGroup",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MealInDays_Groups_IdGroup",
                table: "MealInDays");

            migrationBuilder.DropForeignKey(
                name: "FK_Meals_Groups_IdGroup",
                table: "Meals");

            migrationBuilder.DropIndex(
                name: "IX_Meals_IdGroup",
                table: "Meals");

            migrationBuilder.DropIndex(
                name: "IX_MealInDays_IdGroup",
                table: "MealInDays");

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "Meals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "MealInDays",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Meals_GroupId",
                table: "Meals",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_MealInDays_GroupId",
                table: "MealInDays",
                column: "GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_MealInDays_Groups_GroupId",
                table: "MealInDays",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Meals_Groups_GroupId",
                table: "Meals",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
