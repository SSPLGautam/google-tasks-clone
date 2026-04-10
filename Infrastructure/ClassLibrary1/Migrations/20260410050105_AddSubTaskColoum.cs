using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GooglTask.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSubTaskColoum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ParentTaskId",
                table: "TasksItems",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TasksItems_ParentTaskId",
                table: "TasksItems",
                column: "ParentTaskId");

            migrationBuilder.AddForeignKey(
                name: "FK_TasksItems_TasksItems_ParentTaskId",
                table: "TasksItems",
                column: "ParentTaskId",
                principalTable: "TasksItems",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TasksItems_TasksItems_ParentTaskId",
                table: "TasksItems");

            migrationBuilder.DropIndex(
                name: "IX_TasksItems_ParentTaskId",
                table: "TasksItems");

            migrationBuilder.DropColumn(
                name: "ParentTaskId",
                table: "TasksItems");
        }
    }
}
