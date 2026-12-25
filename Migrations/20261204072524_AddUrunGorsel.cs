using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OtoParcaB2B.Migrations
{
    /// <inheritdoc />
    public partial class AddUrunGorsel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GorselYolu",
                table: "Urunler",
                type: "nvarchar(260)",
                maxLength: 260,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GorselYolu",
                table: "Urunler");
        }
    }
}
