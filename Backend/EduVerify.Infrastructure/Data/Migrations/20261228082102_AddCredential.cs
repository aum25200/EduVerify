using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduVerify.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20261228082102_AddCredential : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Credentials",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StudentId = table.Column<int>(type: "int", nullable: false),
                CredentialType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CredentialNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocumentHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IssuedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsVerified = table.Column<bool>(type: "bit", nullable: false),
                IsRevoked = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Credentials", x => x.Id);
                table.ForeignKey(
                    name: "FK_Credentials_Students_StudentId",
                    column: x => x.StudentId,
                    principalTable: "Students",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Credentials_StudentId",
            table: "Credentials",
            column: "StudentId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Credentials");
    }
}
