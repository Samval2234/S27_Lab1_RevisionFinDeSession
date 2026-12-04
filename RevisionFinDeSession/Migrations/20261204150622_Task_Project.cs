using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RevisionFinDeSession.Migrations
{
    /// <inheritdoc />
    public partial class Task_Project : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "MyTasks",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Comments",
                table: "MyTasks",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "ProjectId",
                table: "MyTasks",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProjetId",
                table: "MyTasks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_MyTasks_ProjectId",
                table: "MyTasks",
                column: "ProjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_MyTasks_Projects_ProjectId",
                table: "MyTasks",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MyTasks_Projects_ProjectId",
                table: "MyTasks");

            migrationBuilder.DropIndex(
                name: "IX_MyTasks_ProjectId",
                table: "MyTasks");

            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "MyTasks");

            migrationBuilder.DropColumn(
                name: "ProjetId",
                table: "MyTasks");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "MyTasks",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<string>(
                name: "Comments",
                table: "MyTasks",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1024)",
                oldMaxLength: 1024);
        }
    }
}
