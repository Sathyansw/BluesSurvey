using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BluesSurvey.Migrations
{
    /// <inheritdoc />
    public partial class firstmigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblMahaweb7Questions",
                columns: table => new
                {
                    qid = table.Column<bool>(type: "bit", nullable: true),
                    qtext = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    qdisplay = table.Column<int>(type: "int", nullable: true),
                    qorder = table.Column<int>(type: "int", nullable: true),
                    spantext = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    spanid = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "tblMahaweb7response",
                columns: table => new
                {
                    responseid = table.Column<int>(type: "int", nullable: true),
                    responsetext = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    qid = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "tblMahawebdata",
                columns: table => new
                {
                    dataid = table.Column<int>(type: "int", nullable: true),
                    responseid = table.Column<int>(type: "int", nullable: true),
                    q1 = table.Column<int>(type: "int", nullable: true),
                    q2 = table.Column<int>(type: "int", nullable: true),
                    q3 = table.Column<int>(type: "int", nullable: true),
                    q4 = table.Column<int>(type: "int", nullable: true),
                    q5 = table.Column<int>(type: "int", nullable: true),
                    q6 = table.Column<int>(type: "int", nullable: true),
                    q7 = table.Column<int>(type: "int", nullable: true),
                    q8 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "tblusers",
                columns: table => new
                {
                    userid = table.Column<int>(type: "int", nullable: true),
                    accountpassword = table.Column<int>(type: "int", nullable: true),
                    email = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.InsertData(
                table: "tblMahaweb7Questions",
                columns: new[] { "qid", "qtext", "qdisplay", "qorder", "spantext", "spanid" },
                columnTypes: new[] { "bit", "varchar(50)", "int", "int", "varchar(50)", "int" },
                values: new object[,]
                {
                    { true, "What is your name?", 1, 1, "Personal Details", 101 },
                    { false, "What is your age?", 1, 2, "Personal Details", 101 },
                    { true, "What is your email?", 1, 3, "Contact Details", 102 },
                    { false, "What is your phone?", 1, 4, "Contact Details", 102 },
                    { true, "What is your address?", 0, 5, "Address Details", 103 },
                    { false, "What is your city?", 1, 6, "Address Details", 103 }
                });

            migrationBuilder.InsertData(
                table: "tblMahaweb7response",
                columns: new[] { "responseid", "responsetext", "qid" },
                columnTypes: new[] { "int", "varchar(50)", "int" },
                values: new object[,]
                {
                    { 1, "Strongly Agree", 1 },
                    { 2, "Agree", 1 },
                    { 3, "Neutral", 1 },
                    { 4, "Disagree", 1 },
                    { 5, "Strongly Disagree", 1 },
                    { 6, "Yes", 2 },
                    { 7, "No", 2 },
                    { 8, "Excellent", 3 },
                    { 9, "Good", 3 },
                    { 10, "Average", 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblMahaweb7Questions");

            migrationBuilder.DropTable(
                name: "tblMahaweb7response");

            migrationBuilder.DropTable(
                name: "tblMahawebdata");

            migrationBuilder.DropTable(
                name: "tblusers");
        }
    }
}
