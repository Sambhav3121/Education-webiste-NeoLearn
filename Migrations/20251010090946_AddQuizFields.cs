using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Neo.Migrations
{
    /// <inheritdoc />
    public partial class AddQuizFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Title",
                table: "Quizzes",
                newName: "QuestionText");

            migrationBuilder.RenameColumn(
                name: "QuestionsJson",
                table: "Quizzes",
                newName: "OptionsJson");

            migrationBuilder.AddColumn<int>(
                name: "CorrectOptionIndex",
                table: "Quizzes",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CorrectOptionIndex",
                table: "Quizzes");

            migrationBuilder.RenameColumn(
                name: "QuestionText",
                table: "Quizzes",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "OptionsJson",
                table: "Quizzes",
                newName: "QuestionsJson");
        }
    }
}
