using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ReligiousTexts.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TraditionEditorialTexts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "editorial_text",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "text", nullable: false),
                    tradition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    language = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    revision = table.Column<int>(type: "integer", nullable: false),
                    body = table.Column<string>(type: "text", nullable: false),
                    basis = table.Column<string>(type: "text", nullable: false),
                    ai_assisted = table.Column<bool>(type: "boolean", nullable: false),
                    origin = table.Column<string>(type: "text", nullable: false),
                    state = table.Column<string>(type: "text", nullable: false),
                    reviewer = table.Column<string>(type: "text", nullable: true),
                    reviewed_on = table.Column<DateOnly>(type: "date", nullable: true),
                    approval_reference = table.Column<string>(type: "text", nullable: true),
                    review_recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    curation_reference = table.Column<string>(type: "text", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_editorial_text", x => x.id);
                    table.CheckConstraint("ck_editorial_text_basis", "basis <> ''");
                    table.CheckConstraint("ck_editorial_text_body", "body <> '' AND char_length(body) <= 4000");
                    table.CheckConstraint("ck_editorial_text_curation_reference", "curation_reference <> ''");
                    table.CheckConstraint("ck_editorial_text_origin", "origin = 'editorial'");
                    table.CheckConstraint("ck_editorial_text_review", "CASE state WHEN 'draft' THEN reviewer IS NULL AND reviewed_on IS NULL AND approval_reference IS NULL AND review_recorded_at IS NULL WHEN 'reviewed' THEN reviewer IS NOT NULL AND reviewer <> '' AND reviewed_on IS NOT NULL AND approval_reference IS NOT NULL AND approval_reference <> '' AND approval_reference <> curation_reference AND review_recorded_at IS NOT NULL ELSE false END");
                    table.CheckConstraint("ck_editorial_text_revision", "revision >= 1");
                    table.CheckConstraint("ck_editorial_text_state", "state IN ('draft', 'reviewed')");
                    table.ForeignKey(
                        name: "fk_editorial_text_traditions_tradition_id",
                        column: x => x.tradition_id,
                        principalSchema: "public",
                        principalTable: "tradition",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "editorial_text_citation",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    bibliographic_reference_id = table.Column<Guid>(type: "uuid", nullable: false),
                    locator = table.Column<string>(type: "text", nullable: false),
                    quotation = table.Column<string>(type: "text", nullable: true),
                    position = table.Column<int>(type: "integer", nullable: false),
                    editorial_text_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_editorial_text_citation", x => x.id);
                    table.CheckConstraint("ck_editorial_text_citation_locator", "locator <> ''");
                    table.CheckConstraint("ck_editorial_text_citation_position", "position >= 1");
                    table.CheckConstraint("ck_editorial_text_citation_quotation", "quotation IS NULL OR char_length(quotation) BETWEEN 1 AND 300");
                    table.ForeignKey(
                        name: "fk_editorial_text_citation_bibliographic_references_bibliograp",
                        column: x => x.bibliographic_reference_id,
                        principalSchema: "public",
                        principalTable: "bibliographic_reference",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_editorial_text_citation_editorial_text_editorial_text_id",
                        column: x => x.editorial_text_id,
                        principalSchema: "public",
                        principalTable: "editorial_text",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_editorial_text_key",
                schema: "public",
                table: "editorial_text",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_editorial_text_tradition_id_language_revision",
                schema: "public",
                table: "editorial_text",
                columns: new[] { "tradition_id", "language", "revision" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_editorial_text_citation_bibliographic_reference_id",
                schema: "public",
                table: "editorial_text_citation",
                column: "bibliographic_reference_id");

            migrationBuilder.CreateIndex(
                name: "ix_editorial_text_citation_editorial_text_id_position",
                schema: "public",
                table: "editorial_text_citation",
                columns: new[] { "editorial_text_id", "position" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "editorial_text_citation",
                schema: "public");

            migrationBuilder.DropTable(
                name: "editorial_text",
                schema: "public");
        }
    }
}
