using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BluesSurvey.Migrations
{
    /// <inheritdoc />
    public partial class initialcreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblData",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false),
                    qid = table.Column<int>(type: "int", nullable: true),
                    langid = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblData", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tblMahaweb7Questions",
                columns: table => new
                {
                    qid = table.Column<int>(type: "int", nullable: false),
                    qtext = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    qdisplay = table.Column<int>(type: "int", nullable: true),
                    qorder = table.Column<int>(type: "int", nullable: true),
                    spantext = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    spanid = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblMahaweb7Questions", x => x.qid);
                });

            migrationBuilder.CreateTable(
                name: "tblMahaweb7response",
                columns: table => new
                {
                    Responseid = table.Column<int>(type: "int", nullable: false),
                    ResponseText = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    qid = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblMahaweb7response", x => x.Responseid);
                    table.ForeignKey(
                        name: "FK_tblResponse_tblResponse",
                        column: x => x.qid,
                        principalTable: "tblMahaweb7Questions",
                        principalColumn: "qid");
                });

            migrationBuilder.InsertData(
                table: "tblMahaweb7Questions",
                columns: new[] { "qid", "qdisplay", "qorder", "qtext", "spanid", "spantext" },
                values: new object[,]
                {
                    { 1, 1, 1, "What is your name?", 101, "Personal Details" },
                    { 2, 1, 2, "What is your age?", 101, "Personal Details" },
                    { 3, 1, 3, "What is your email?", 102, "Contact Details" },
                    { 4, 1, 4, "What is your phone?", 102, "Contact Details" },
                    { 5, 0, 5, "What is your address?", 103, "Address Details" },
                    { 6, 1, 6, "What is your city?", 103, "Address Details" }
                });

            migrationBuilder.InsertData(
                table: "tblMahaweb7response",
                columns: new[] { "Responseid", "ResponseText", "qid" },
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

            migrationBuilder.CreateIndex(
                name: "IX_tblMahaweb7response_qid",
                table: "tblMahaweb7response",
                column: "qid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblData");

            migrationBuilder.DropTable(
                name: "tblMahaweb7response");

            migrationBuilder.DropTable(
                name: "tblMahaweb7Questions");
        }
    }
}
