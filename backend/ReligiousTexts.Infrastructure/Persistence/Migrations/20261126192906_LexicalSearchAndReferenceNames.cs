using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ReligiousTexts.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class LexicalSearchAndReferenceNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "revision_search_data",
                schema: "public",
                columns: table => new
                {
                    revision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    method = table.Column<string>(type: "text", nullable: false),
                    method_version = table.Column<int>(type: "integer", nullable: false),
                    segment_count = table.Column<int>(type: "integer", nullable: false),
                    verdict_reason = table.Column<string>(type: "text", nullable: false),
                    built_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_revision_search_data", x => x.revision_id);
                    table.CheckConstraint("ck_revision_search_data_method", "method ~ '^[a-z][a-z0-9-]{0,31}$'");
                    table.CheckConstraint("ck_revision_search_data_method_version", "method_version >= 1");
                    table.CheckConstraint("ck_revision_search_data_segment_count", "segment_count >= 1");
                    table.ForeignKey(
                        name: "fk_revision_search_data_text_version_revision_revision_id",
                        column: x => x.revision_id,
                        principalSchema: "public",
                        principalTable: "text_version_revision",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "work_reference_name",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    work_id = table.Column<Guid>(type: "uuid", nullable: false),
                    language = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    value = table.Column<string>(type: "text", nullable: false),
                    folded_value = table.Column<string>(type: "text", nullable: false),
                    kind = table.Column<string>(type: "text", nullable: false),
                    basis = table.Column<string>(type: "text", nullable: false),
                    decision_reference = table.Column<string>(type: "text", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_work_reference_name", x => x.id);
                    table.CheckConstraint("ck_work_reference_name_folded", "char_length(folded_value) >= 1");
                    table.CheckConstraint("ck_work_reference_name_kind", "kind IN ('name', 'abbreviation')");
                    table.CheckConstraint("ck_work_reference_name_value", "char_length(value) BETWEEN 1 AND 100 AND value = btrim(value)");
                    table.ForeignKey(
                        name: "fk_work_reference_name_work_work_id",
                        column: x => x.work_id,
                        principalSchema: "public",
                        principalTable: "work",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "segment_search_data",
                schema: "public",
                columns: table => new
                {
                    segment_id = table.Column<long>(type: "bigint", nullable: false),
                    revision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    folded = table.Column<string>(type: "text", nullable: false),
                    tokens = table.Column<string>(type: "text", nullable: false),
                    folded_tokens = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_segment_search_data", x => x.segment_id);
                    table.CheckConstraint("ck_segment_search_data_token_lines", "left(tokens, 1) = ' ' AND left(folded_tokens, 1) = ' '");
                    table.ForeignKey(
                        name: "fk_segment_search_data_revision_search_data_revision_id",
                        column: x => x.revision_id,
                        principalSchema: "public",
                        principalTable: "revision_search_data",
                        principalColumn: "revision_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_segment_search_data_segment_segment_id_revision_id",
                        columns: x => new { x.segment_id, x.revision_id },
                        principalSchema: "public",
                        principalTable: "segment",
                        principalColumns: new[] { "id", "revision_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_segment_search_data_revision_id",
                schema: "public",
                table: "segment_search_data",
                column: "revision_id");

            migrationBuilder.CreateIndex(
                name: "ix_segment_search_data_segment_id_revision_id",
                schema: "public",
                table: "segment_search_data",
                columns: new[] { "segment_id", "revision_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_work_reference_name_folded_value",
                schema: "public",
                table: "work_reference_name",
                column: "folded_value");

            migrationBuilder.CreateIndex(
                name: "ix_work_reference_name_work_id_language_value",
                schema: "public",
                table: "work_reference_name",
                columns: new[] { "work_id", "language", "value" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "segment_search_data",
                schema: "public");

            migrationBuilder.DropTable(
                name: "work_reference_name",
                schema: "public");

            migrationBuilder.DropTable(
                name: "revision_search_data",
                schema: "public");
        }
    }
}
