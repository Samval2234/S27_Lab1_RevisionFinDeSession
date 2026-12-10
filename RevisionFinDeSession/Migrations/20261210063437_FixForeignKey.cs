using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RevisionFinDeSession.Migrations
{
    /// <inheritdoc />
    public partial class FixForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.CreateIndex(
                name: "IX_MyTasks_ProjetId",
                table: "MyTasks",
                column: "ProjetId");

            migrationBuilder.AddForeignKey(
                name: "FK_MyTasks_Projects_ProjetId",
                table: "MyTasks",
                column: "ProjetId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MyTasks_Projects_ProjetId",
                table: "MyTasks");

            migrationBuilder.DropIndex(
                name: "IX_MyTasks_ProjetId",
                table: "MyTasks");

            migrationBuilder.AddColumn<int>(
                name: "ProjectId",
                table: "MyTasks",
                type: "int",
                nullable: true);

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
    }
}
