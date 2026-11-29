using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookSwap.Migrations
{
    /// <inheritdoc />
    public partial class AddSellerToBook : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SellerId",
                table: "Books",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Books_SellerId",
                table: "Books",
                column: "SellerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_AspNetUsers_SellerId",
                table: "Books",
                column: "SellerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_AspNetUsers_SellerId",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_Books_SellerId",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "SellerId",
                table: "Books");
        }
    }
}
