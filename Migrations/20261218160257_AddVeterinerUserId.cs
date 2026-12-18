using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebProgVetKlinik.Migrations
{
    /// <inheritdoc />
    public partial class AddVeterinerUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Veterinerler_UserId",
                table: "Veterinerler",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Veterinerler_AspNetUsers_UserId",
                table: "Veterinerler",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Veterinerler_AspNetUsers_UserId",
                table: "Veterinerler");

            migrationBuilder.DropIndex(
                name: "IX_Veterinerler_UserId",
                table: "Veterinerler");
        }
    }
}
