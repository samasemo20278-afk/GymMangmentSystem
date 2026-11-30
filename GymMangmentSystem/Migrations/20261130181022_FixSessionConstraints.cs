using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymMangmentSystem.Migrations
{
    /// <inheritdoc />
    public partial class FixSessionConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_startEndDateConstraint",
                table: "Sessions");

            migrationBuilder.AddCheckConstraint(
                name: "ck_startEndDateConstraint",
                table: "Sessions",
                sql: " EndDate > StartDate ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_startEndDateConstraint",
                table: "Sessions");

            migrationBuilder.AddCheckConstraint(
                name: "ck_startEndDateConstraint",
                table: "Sessions",
                sql: "EndDate > StartDate ");
        }
    }
}
