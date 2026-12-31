using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduVerify.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20261228122315_FixConsentRecruiterIdentityId : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "IdentityUserId",
            table: "Students",
            type: "nvarchar(450)",
            maxLength: 450,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)",
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "RecruiterId",
            table: "ConsentRequests",
            type: "nvarchar(450)",
            maxLength: 450,
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.CreateIndex(
            name: "IX_Students_IdentityUserId",
            table: "Students",
            column: "IdentityUserId",
            unique: true,
            filter: "[IdentityUserId] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Students_IdentityUserId",
            table: "Students");

        migrationBuilder.AlterColumn<string>(
            name: "IdentityUserId",
            table: "Students",
            type: "nvarchar(max)",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(450)",
            oldMaxLength: 450,
            oldNullable: true);

        migrationBuilder.AlterColumn<int>(
            name: "RecruiterId",
            table: "ConsentRequests",
            type: "int",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(450)",
            oldMaxLength: 450);
    }
}
