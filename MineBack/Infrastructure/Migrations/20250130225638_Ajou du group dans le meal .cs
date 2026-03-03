using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Ajoudugroupdanslemeal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "Meals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdGroup",
                table: "Meals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Meals_GroupId",
                table: "Meals",
                column: "GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Meals_Groups_GroupId",
                table: "Meals",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Meals_Groups_GroupId",
                table: "Meals");

            migrationBuilder.DropIndex(
                name: "IX_Meals_GroupId",
                table: "Meals");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "Meals");

            migrationBuilder.DropColumn(
                name: "IdGroup",
                table: "Meals");
        }
    }
}
