using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BluesSurvey.Migrations
{
    /// <inheritdoc />
    public partial class UpdateResponse124 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 124,
                column: "ResponseText",
                value: "Otra opción");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 124,
                column: "ResponseText",
                value: "Otra");
        }
    }
}
