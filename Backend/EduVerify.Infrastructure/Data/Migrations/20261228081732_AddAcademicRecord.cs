using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduVerify.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20261228081732_AddAcademicRecord : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AcademicRecords",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StudentId = table.Column<int>(type: "int", nullable: false),
                CourseName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Semester = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CGPA = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                PassingYear = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsVerified = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AcademicRecords", x => x.Id);
                table.ForeignKey(
                    name: "FK_AcademicRecords_Students_StudentId",
                    column: x => x.StudentId,
                    principalTable: "Students",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AcademicRecords_StudentId",
            table: "AcademicRecords",
            column: "StudentId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AcademicRecords");
    }
}
