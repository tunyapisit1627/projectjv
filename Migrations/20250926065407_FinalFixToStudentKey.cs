using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace projectjv.Migrations
{
    /// <inheritdoc />
    public partial class FinalFixToStudentKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

           

           

            migrationBuilder.CreateTable(
                name: "AttributeEvaluation",
                columns: table => new
                {
                    EvaluationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    StudentID = table.Column<string>(type: "char(13)", maxLength: 13, nullable: false, collation: "utf8_general_ci"),
                    GroupID = table.Column<int>(type: "int", nullable: false),
                    s_year = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    term = table.Column<int>(type: "int", nullable: true),
                    Attr1_รักชาติ = table.Column<int>(type: "int", nullable: false),
                    Attr2_ซื่อสัตย์ = table.Column<int>(type: "int", nullable: false),
                    Attr3_มีวินัย = table.Column<int>(type: "int", nullable: false),
                    Attr4_ใฝ่เรียนรู้ = table.Column<int>(type: "int", nullable: false),
                    Attr5_อยู่อย่างพอเพียง = table.Column<int>(type: "int", nullable: false),
                    Attr6_มุ่งมั่นทำงาน = table.Column<int>(type: "int", nullable: false),
                    Attr7_รักความเป็นไทย = table.Column<int>(type: "int", nullable: false),
                    Attr8_มีจิตสาธารณะ = table.Column<int>(type: "int", nullable: false),
                    FinalAttributeGrade = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttributeEvaluation", x => x.EvaluationID);
                    table.ForeignKey(
                        name: "FK_AttributeEvaluation_groups_GroupID",
                        column: x => x.GroupID,
                        principalTable: "groups",
                        principalColumn: "GroupID",
                        onDelete: ReferentialAction.Cascade);
                   
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_AttributeEvaluation_GroupID",
                table: "AttributeEvaluation",
                column: "GroupID");

            migrationBuilder.CreateIndex(
                name: "IX_AttributeEvaluation_StudentID",
                table: "AttributeEvaluation",
                column: "StudentID");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "activitybudgettype");

            migrationBuilder.DropTable(
                name: "activityresponsibility");

            migrationBuilder.DropTable(
                name: "annualproject");

            migrationBuilder.DropTable(
                name: "approvesdqeq");

            migrationBuilder.DropTable(
                name: "approvevisit");

            migrationBuilder.DropTable(
                name: "attendancedetail");

            migrationBuilder.DropTable(
                name: "AttributeEvaluation");

            migrationBuilder.DropTable(
                name: "behavior");

            migrationBuilder.DropTable(
                name: "behavioradd");

            migrationBuilder.DropTable(
                name: "behaviordetail");

            migrationBuilder.DropTable(
                name: "category");

            migrationBuilder.DropTable(
                name: "characterAssessment");

            migrationBuilder.DropTable(
                name: "checkname");

            migrationBuilder.DropTable(
                name: "D_Course");

            migrationBuilder.DropTable(
                name: "dbuy");

            migrationBuilder.DropTable(
                name: "dcourse");

            migrationBuilder.DropTable(
                name: "dcouseregister");

            migrationBuilder.DropTable(
                name: "eq");

            migrationBuilder.DropTable(
                name: "hbuy");

            migrationBuilder.DropTable(
                name: "hcouseregister");

            migrationBuilder.DropTable(
                name: "holidays");

            migrationBuilder.DropTable(
                name: "homeroom");

            migrationBuilder.DropTable(
                name: "levelDb");

            migrationBuilder.DropTable(
                name: "LowAttendanceStudent");

            migrationBuilder.DropTable(
                name: "menumainregister");

            migrationBuilder.DropTable(
                name: "menusubregister");

            migrationBuilder.DropTable(
                name: "menusubregisterGroup");

            migrationBuilder.DropTable(
                name: "networkgroup");

            migrationBuilder.DropTable(
                name: "Parentschool");

            migrationBuilder.DropTable(
                name: "period");

            migrationBuilder.DropTable(
                name: "periodDay");

            migrationBuilder.DropTable(
                name: "rfid");

            migrationBuilder.DropTable(
                name: "scantime");

            migrationBuilder.DropTable(
                name: "sdq");

            migrationBuilder.DropTable(
                name: "studentdeletereasons");

            migrationBuilder.DropTable(
                name: "studentgrades");

            migrationBuilder.DropTable(
                name: "studentgroup");

            migrationBuilder.DropTable(
                name: "studentsfall");

            migrationBuilder.DropTable(
                name: "telegramsetting");

            migrationBuilder.DropTable(
                name: "tutorial");

            migrationBuilder.DropTable(
                name: "typebehavior");

            migrationBuilder.DropTable(
                name: "vehicle");

            migrationBuilder.DropTable(
                name: "visit");

            migrationBuilder.DropTable(
                name: "subactivity");

            migrationBuilder.DropTable(
                name: "attendance");

            migrationBuilder.DropTable(
                name: "course");

            migrationBuilder.DropTable(
                name: "menusub");

            migrationBuilder.DropTable(
                name: "network");

            migrationBuilder.DropTable(
                name: "systemsetting");

            migrationBuilder.DropTable(
                name: "typevehicle");

            migrationBuilder.DropTable(
                name: "student");

            migrationBuilder.DropTable(
                name: "mainactivity");

            migrationBuilder.DropTable(
                name: "groups");

            migrationBuilder.DropTable(
                name: "menumain");

            migrationBuilder.DropTable(
                name: "districts");

            migrationBuilder.DropTable(
                name: "provinces");

            migrationBuilder.DropTable(
                name: "subdistricts");

            migrationBuilder.DropTable(
                name: "room");

            migrationBuilder.DropTable(
                name: "account");

            migrationBuilder.DropTable(
                name: "projectssetting");

            migrationBuilder.DropTable(
                name: "level");

            migrationBuilder.DropTable(
                name: "groupuser");

            migrationBuilder.DropTable(
                name: "teacher");

            migrationBuilder.DropTable(
                name: "title");
        }
    }
}
