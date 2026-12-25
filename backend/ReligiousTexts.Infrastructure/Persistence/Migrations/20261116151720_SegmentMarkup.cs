using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReligiousTexts.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SegmentMarkup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "markup",
                schema: "public",
                table: "segment",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_segment_markup",
                schema: "public",
                table: "segment",
                sql: "markup IS NULL OR jsonb_typeof(markup) = 'object'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_segment_markup",
                schema: "public",
                table: "segment");

            migrationBuilder.DropColumn(
                name: "markup",
                schema: "public",
                table: "segment");
        }
    }
}
