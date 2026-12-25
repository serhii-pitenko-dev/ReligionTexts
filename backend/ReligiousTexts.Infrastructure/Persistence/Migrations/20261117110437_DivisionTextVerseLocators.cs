using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReligiousTexts.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DivisionTextVerseLocators : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_segment_locator_set_method",
                schema: "public",
                table: "segment_locator_set");

            migrationBuilder.DropIndex(
                name: "ix_segment_locator_set_id_segment_id",
                schema: "public",
                table: "segment_locator");

            migrationBuilder.AddColumn<string>(
                name: "closing",
                schema: "public",
                table: "division",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "title",
                schema: "public",
                table: "division",
                type: "text",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_segment_locator_set_method",
                schema: "public",
                table: "segment_locator_set",
                sql: "method IN ('usfx_bcv', 'verse_number')");

            migrationBuilder.CreateIndex(
                name: "ix_segment_locator_set_id_segment_id",
                schema: "public",
                table: "segment_locator",
                columns: new[] { "set_id", "segment_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_segment_locator_set_method",
                schema: "public",
                table: "segment_locator_set");

            migrationBuilder.DropIndex(
                name: "ix_segment_locator_set_id_segment_id",
                schema: "public",
                table: "segment_locator");

            migrationBuilder.DropColumn(
                name: "closing",
                schema: "public",
                table: "division");

            migrationBuilder.DropColumn(
                name: "title",
                schema: "public",
                table: "division");

            migrationBuilder.AddCheckConstraint(
                name: "ck_segment_locator_set_method",
                schema: "public",
                table: "segment_locator_set",
                sql: "method IN ('usfx_bcv')");

            migrationBuilder.CreateIndex(
                name: "ix_segment_locator_set_id_segment_id",
                schema: "public",
                table: "segment_locator",
                columns: new[] { "set_id", "segment_id" },
                unique: true);
        }
    }
}
