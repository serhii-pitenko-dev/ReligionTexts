using Microsoft.EntityFrameworkCore.Migrations;
using NpgsqlTypes;

#nullable disable

namespace ReligiousTexts.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FullTextSearch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // M10, SRCH-04 (Bridge run 20261127-001). Search data of method rt-lexical v1 is derived data that v2 never uses
            // and `search index` rebuilds. It is removed first, so the generated column below is never computed from a row
            // whose dataset may have lost its LexicalIndexing or reading permission since that row was built: every vector
            // is computed when `search index` writes its row under the verdicts of that moment. Source texts are untouched.
            migrationBuilder.Sql("DELETE FROM public.segment_search_data; DELETE FROM public.revision_search_data;");

            migrationBuilder.AddColumn<string>(
                name: "full_text_input",
                schema: "public",
                table: "segment_search_data",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "text_search_config",
                schema: "public",
                table: "segment_search_data",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<NpgsqlTsVector>(
                name: "full_text",
                schema: "public",
                table: "segment_search_data",
                type: "tsvector",
                nullable: true,
                computedColumnSql: "CASE text_search_config WHEN 'english' THEN to_tsvector('english'::regconfig, full_text_input) WHEN 'russian' THEN to_tsvector('russian'::regconfig, full_text_input) ELSE to_tsvector('simple'::regconfig, full_text_input) END",
                stored: true);

            migrationBuilder.CreateIndex(
                name: "ix_segment_search_data_full_text",
                schema: "public",
                table: "segment_search_data",
                column: "full_text")
                .Annotation("Npgsql:IndexMethod", "gin");

            migrationBuilder.AddCheckConstraint(
                name: "ck_segment_search_data_full_text_input",
                schema: "public",
                table: "segment_search_data",
                sql: "left(full_text_input, 1) = ' '");

            migrationBuilder.AddCheckConstraint(
                name: "ck_segment_search_data_text_search_config",
                schema: "public",
                table: "segment_search_data",
                sql: "text_search_config IN ('english', 'russian', 'simple')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_segment_search_data_full_text",
                schema: "public",
                table: "segment_search_data");

            migrationBuilder.DropCheckConstraint(
                name: "ck_segment_search_data_full_text_input",
                schema: "public",
                table: "segment_search_data");

            migrationBuilder.DropCheckConstraint(
                name: "ck_segment_search_data_text_search_config",
                schema: "public",
                table: "segment_search_data");

            migrationBuilder.DropColumn(
                name: "full_text",
                schema: "public",
                table: "segment_search_data");

            migrationBuilder.DropColumn(
                name: "full_text_input",
                schema: "public",
                table: "segment_search_data");

            migrationBuilder.DropColumn(
                name: "text_search_config",
                schema: "public",
                table: "segment_search_data");
        }
    }
}
