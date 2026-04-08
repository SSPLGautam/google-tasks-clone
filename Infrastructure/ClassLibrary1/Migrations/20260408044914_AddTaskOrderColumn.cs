using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GooglTask.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskOrderColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Order",
                table: "TasksItems",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Order",
                table: "TasksItems");
        }
    }
}
