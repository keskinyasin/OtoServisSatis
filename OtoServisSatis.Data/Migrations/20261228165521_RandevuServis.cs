using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OtoServisSatis.Data.Migrations
{
    /// <inheritdoc />
    public partial class RandevuServis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ServisId",
                table: "Randevular",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_ServisId",
                table: "Randevular",
                column: "ServisId");

            migrationBuilder.AddForeignKey(
                name: "FK_Randevular_Servisler_ServisId",
                table: "Randevular",
                column: "ServisId",
                principalTable: "Servisler",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Randevular_Servisler_ServisId",
                table: "Randevular");

            migrationBuilder.DropIndex(
                name: "IX_Randevular_ServisId",
                table: "Randevular");

            migrationBuilder.DropColumn(
                name: "ServisId",
                table: "Randevular");
        }
    }
}
