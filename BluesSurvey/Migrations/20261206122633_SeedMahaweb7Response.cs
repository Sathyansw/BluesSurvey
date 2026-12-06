using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BluesSurvey.Migrations
{
    /// <inheritdoc />
    public partial class SeedMahaweb7Response : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "tblMahaweb7response",
                columns: new[] { "Responseid", "ResponseText", "qid" },
                values: new object[,]
                {
                    { 1, "Excellent", 1 },
                    { 2, "Very Good", 1 },
                    { 3, "Good", 1 },
                    { 4, "Average", 1 },
                    { 101, "Excelente", 1 },
                    { 102, "Muy bueno", 1 },
                    { 103, "Bueno", 1 },
                    { 104, "Regular", 1 },
                    { 5, "Under 18", 2 },
                    { 6, "18-25", 2 },
                    { 7, "26-40", 2 },
                    { 8, "Above 40", 2 },
                    { 105, "Menos de 18", 2 },
                    { 106, "18-25", 2 },
                    { 107, "26-40", 2 },
                    { 108, "Más de 40", 2 },
                    { 9, "Gmail", 3 },
                    { 10, "Outlook", 3 },
                    { 11, "Yahoo", 3 },
                    { 12, "Other", 3 },
                    { 109, "Gmail", 3 },
                    { 110, "Outlook", 3 },
                    { 111, "Yahoo", 3 },
                    { 112, "Otro", 3 },
                    { 13, "Mobile", 4 },
                    { 14, "Landline", 4 },
                    { 15, "Both", 4 },
                    { 16, "Other", 4 },
                    { 113, "Teléfono móvil", 4 },
                    { 114, "Teléfono fijo", 4 },
                    { 115, "Ambos", 4 },
                    { 116, "Otro", 4 },
                    { 17, "Home Address", 5 },
                    { 18, "Office Address", 5 },
                    { 19, "Temporary Address", 5 },
                    { 20, "Other", 5 },
                    { 117, "Dirección particular", 5 },
                    { 118, "Dirección de oficina", 5 },
                    { 119, "Dirección temporal", 5 },
                    { 120, "Otro", 5 },
                    { 21, "Chennai", 6 },
                    { 22, "Coimbatore", 6 },
                    { 23, "Bangalore", 6 },
                    { 24, "Other", 6 },
                    { 121, "Chennai", 6 },
                    { 122, "Coimbatore", 6 },
                    { 123, "Bangalore", 6 },
                    { 124, "Otra opción", 6 },
                    { 25, "India", 7 },
                    { 26, "United States", 7 },
                    { 27, "United Kingdom", 7 },
                    { 28, "Other", 7 },
                    { 125, "India", 7 },
                    { 126, "Estados Unidos", 7 },
                    { 127, "Reino Unido", 7 },
                    { 128, "Otro", 7 },
                    { 29, "Software Developer", 8 },
                    { 30, "Teacher", 8 },
                    { 31, "Business Owner", 8 },
                    { 32, "Other", 8 },
                    { 129, "Desarrollador de software", 8 },
                    { 130, "Profesor", 8 },
                    { 131, "Propietario de negocio", 8 },
                    { 132, "Otro", 8 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "DELETE FROM [dbo].[tblMahaweb7response] WHERE [Responseid] BETWEEN 1 AND 32 OR [Responseid] BETWEEN 101 AND 132;");
        }
    }
}
