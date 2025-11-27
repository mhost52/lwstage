using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyFancyCV.Migrations
{
    public partial class aas : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmployerId",
                table: "JobPostings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_JobPostings_EmployerId",
                table: "JobPostings",
                column: "EmployerId");

            migrationBuilder.AddForeignKey(
                name: "FK_JobPostings_Employer_EmployerId",
                table: "JobPostings",
                column: "EmployerId",
                principalTable: "Employer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobPostings_Employer_EmployerId",
                table: "JobPostings");

            migrationBuilder.DropIndex(
                name: "IX_JobPostings_EmployerId",
                table: "JobPostings");

            migrationBuilder.DropColumn(
                name: "EmployerId",
                table: "JobPostings");
        }
    }
}
