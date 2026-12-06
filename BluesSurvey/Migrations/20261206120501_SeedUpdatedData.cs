using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BluesSurvey.Migrations
{
    /// <inheritdoc />
    public partial class SeedUpdatedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "tblMahaweb7Questions",
                keyColumn: "qid",
                keyValue: 1,
                column: "spantext",
                value: "¿Cuál es tu nombre?");

            migrationBuilder.UpdateData(
                table: "tblMahaweb7Questions",
                keyColumn: "qid",
                keyValue: 2,
                columns: new[] { "spanid", "spantext" },
                values: new object[] { 102, "¿Cuál es tu edad?" });

            migrationBuilder.UpdateData(
                table: "tblMahaweb7Questions",
                keyColumn: "qid",
                keyValue: 3,
                columns: new[] { "spanid", "spantext" },
                values: new object[] { 103, "¿Cuál es tu correo electrónico?" });

            migrationBuilder.UpdateData(
                table: "tblMahaweb7Questions",
                keyColumn: "qid",
                keyValue: 4,
                columns: new[] { "qtext", "spanid", "spantext" },
                values: new object[] { "What is your phone number?", 104, "¿Cuál es tu número de teléfono?" });

            migrationBuilder.UpdateData(
                table: "tblMahaweb7Questions",
                keyColumn: "qid",
                keyValue: 5,
                columns: new[] { "qdisplay", "spanid", "spantext" },
                values: new object[] { 1, 105, "¿Cuál es tu dirección?" });

            migrationBuilder.UpdateData(
                table: "tblMahaweb7Questions",
                keyColumn: "qid",
                keyValue: 6,
                columns: new[] { "spanid", "spantext" },
                values: new object[] { 106, "¿En qué ciudad vives?" });

            migrationBuilder.InsertData(
                table: "tblMahaweb7Questions",
                columns: new[] { "qid", "qdisplay", "qorder", "qtext", "spanid", "spantext" },
                values: new object[,]
                {
                    { 7, 1, 7, "What is your country?", 107, "¿En qué país vives?" },
                    { 8, 1, 8, "What is your occupation?", 108, "¿Cuál es tu ocupación?" }
                });

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 1,
                column: "ResponseText",
                value: "Excellent");

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 2,
                column: "ResponseText",
                value: "Very Good");

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 3,
                column: "ResponseText",
                value: "Good");

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 4,
                column: "ResponseText",
                value: "Average");

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 5,
                columns: new[] { "ResponseText", "qid" },
                values: new object[] { "Under 18", 2 });

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 6,
                column: "ResponseText",
                value: "18-25");

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 7,
                column: "ResponseText",
                value: "26-40");

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 8,
                columns: new[] { "ResponseText", "qid" },
                values: new object[] { "Above 40", 2 });

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 9,
                column: "ResponseText",
                value: "Gmail");

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 10,
                column: "ResponseText",
                value: "Outlook");

            migrationBuilder.InsertData(
                table: "tblMahaweb7response",
                columns: new[] { "Responseid", "ResponseText", "qid" },
                values: new object[,]
                {
                    { 11, "Yahoo", 3 },
                    { 12, "Other", 3 },
                    { 13, "Mobile", 4 },
                    { 14, "Landline", 4 },
                    { 15, "Both", 4 },
                    { 16, "Other", 4 },
                    { 17, "Home Address", 5 },
                    { 18, "Office Address", 5 },
                    { 19, "Temporary Address", 5 },
                    { 20, "Other", 5 },
                    { 21, "Chennai", 6 },
                    { 22, "Coimbatore", 6 },
                    { 23, "Bangalore", 6 },
                    { 24, "Other", 6 },
                    { 101, "Excelente", 1 },
                    { 102, "Muy bueno", 1 },
                    { 103, "Bueno", 1 },
                    { 104, "Regular", 1 },
                    { 105, "Menos de 18", 2 },
                    { 106, "18-25", 2 },
                    { 107, "26-40", 2 },
                    { 108, "Más de 40", 2 },
                    { 109, "Gmail", 3 },
                    { 110, "Outlook", 3 },
                    { 111, "Yahoo", 3 },
                    { 112, "Otro", 3 },
                    { 113, "Teléfono móvil", 4 },
                    { 114, "Teléfono fijo", 4 },
                    { 115, "Ambos", 4 },
                    { 116, "Otro", 4 },
                    { 117, "Dirección particular", 5 },
                    { 118, "Dirección de oficina", 5 },
                    { 119, "Dirección temporal", 5 },
                    { 120, "Otro", 5 },
                    { 121, "Chennai", 6 },
                    { 122, "Coimbatore", 6 },
                    { 123, "Bangalore", 6 },
                    { 124, "Otra", 6 },
                    { 25, "India", 7 },
                    { 26, "United States", 7 },
                    { 27, "United Kingdom", 7 },
                    { 28, "Other", 7 },
                    { 29, "Software Developer", 8 },
                    { 30, "Teacher", 8 },
                    { 31, "Business Owner", 8 },
                    { 32, "Other", 8 },
                    { 125, "India", 7 },
                    { 126, "Estados Unidos", 7 },
                    { 127, "Reino Unido", 7 },
                    { 128, "Otro", 7 },
                    { 129, "Desarrollador de software", 8 },
                    { 130, "Profesor", 8 },
                    { 131, "Propietario de negocio", 8 },
                    { 132, "Otro", 8 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7Questions",
                keyColumn: "qid",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "tblMahaweb7Questions",
                keyColumn: "qid",
                keyValue: 8);

            migrationBuilder.UpdateData(
                table: "tblMahaweb7Questions",
                keyColumn: "qid",
                keyValue: 1,
                column: "spantext",
                value: "Personal Details");

            migrationBuilder.UpdateData(
                table: "tblMahaweb7Questions",
                keyColumn: "qid",
                keyValue: 2,
                columns: new[] { "spanid", "spantext" },
                values: new object[] { 101, "Personal Details" });

            migrationBuilder.UpdateData(
                table: "tblMahaweb7Questions",
                keyColumn: "qid",
                keyValue: 3,
                columns: new[] { "spanid", "spantext" },
                values: new object[] { 102, "Contact Details" });

            migrationBuilder.UpdateData(
                table: "tblMahaweb7Questions",
                keyColumn: "qid",
                keyValue: 4,
                columns: new[] { "qtext", "spanid", "spantext" },
                values: new object[] { "What is your phone?", 102, "Contact Details" });

            migrationBuilder.UpdateData(
                table: "tblMahaweb7Questions",
                keyColumn: "qid",
                keyValue: 5,
                columns: new[] { "qdisplay", "spanid", "spantext" },
                values: new object[] { 0, 103, "Address Details" });

            migrationBuilder.UpdateData(
                table: "tblMahaweb7Questions",
                keyColumn: "qid",
                keyValue: 6,
                columns: new[] { "spanid", "spantext" },
                values: new object[] { 103, "Address Details" });

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 1,
                column: "ResponseText",
                value: "Strongly Agree");

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 2,
                column: "ResponseText",
                value: "Agree");

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 3,
                column: "ResponseText",
                value: "Neutral");

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 4,
                column: "ResponseText",
                value: "Disagree");

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 5,
                columns: new[] { "ResponseText", "qid" },
                values: new object[] { "Strongly Disagree", 1 });

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 6,
                column: "ResponseText",
                value: "Yes");

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 7,
                column: "ResponseText",
                value: "No");

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 8,
                columns: new[] { "ResponseText", "qid" },
                values: new object[] { "Excellent", 3 });

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 9,
                column: "ResponseText",
                value: "Good");

            migrationBuilder.UpdateData(
                table: "tblMahaweb7response",
                keyColumn: "Responseid",
                keyValue: 10,
                column: "ResponseText",
                value: "Average");
        }
    }
}
