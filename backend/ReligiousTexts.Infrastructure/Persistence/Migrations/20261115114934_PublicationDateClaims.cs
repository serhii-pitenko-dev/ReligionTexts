using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ReligiousTexts.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PublicationDateClaims : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "publication_date_claim",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "text", nullable: false),
                    publication_id = table.Column<Guid>(type: "uuid", nullable: false),
                    @event = table.Column<string>(name: "event", type: "text", nullable: false),
                    event_type = table.Column<string>(type: "text", nullable: false),
                    date_kind = table.Column<string>(type: "text", nullable: false),
                    earliest_year = table.Column<int>(type: "integer", nullable: true),
                    latest_year = table.Column<int>(type: "integer", nullable: true),
                    precision = table.Column<string>(type: "text", nullable: true),
                    circa = table.Column<bool>(type: "boolean", nullable: false),
                    source_expression = table.Column<string>(type: "text", nullable: false),
                    claim_type = table.Column<string>(type: "text", nullable: false),
                    basis = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    verification_level = table.Column<string>(type: "text", nullable: false),
                    checked_on = table.Column<DateOnly>(type: "date", nullable: false),
                    verification_basis = table.Column<string>(type: "text", nullable: false),
                    decision_reference = table.Column<string>(type: "text", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_publication_date_claim", x => x.id);
                    table.CheckConstraint("ck_publication_date_claim_basis", "basis IN ('palaeographic', 'radiocarbon', 'colophon', 'internal_evidence', 'citation_by_later_authors', 'catalogue_statement', 'traditional_account', 'other')");
                    table.CheckConstraint("ck_publication_date_claim_claim_type", "claim_type IN ('traditional', 'scholarly', 'catalogue', 'bibliographic')");
                    table.CheckConstraint("ck_publication_date_claim_date_kind", "date_kind IN ('point', 'range', 'terminus_post_quem', 'terminus_ante_quem', 'unknown')");
                    table.CheckConstraint("ck_publication_date_claim_date_shape", "CASE date_kind WHEN 'point' THEN earliest_year IS NOT NULL AND latest_year IS NOT NULL AND precision IS NOT NULL AND (latest_year - earliest_year + 1) = CASE precision WHEN 'year' THEN 1 WHEN 'decade' THEN 10 WHEN 'century' THEN 100 WHEN 'millennium' THEN 1000 END WHEN 'range' THEN earliest_year IS NOT NULL AND latest_year IS NOT NULL AND precision IS NOT NULL AND (latest_year - earliest_year + 1) >= 2 AND (latest_year - earliest_year + 1) % CASE precision WHEN 'year' THEN 1 WHEN 'decade' THEN 10 WHEN 'century' THEN 100 WHEN 'millennium' THEN 1000 END = 0 AND (latest_year - earliest_year + 1) >= 2 * CASE precision WHEN 'year' THEN 1 WHEN 'decade' THEN 10 WHEN 'century' THEN 100 WHEN 'millennium' THEN 1000 END WHEN 'terminus_post_quem' THEN earliest_year IS NOT NULL AND latest_year IS NULL AND precision IS NOT NULL WHEN 'terminus_ante_quem' THEN earliest_year IS NULL AND latest_year IS NOT NULL AND precision IS NOT NULL WHEN 'unknown' THEN earliest_year IS NULL AND latest_year IS NULL AND precision IS NULL AND NOT circa ELSE false END");
                    table.CheckConstraint("ck_publication_date_claim_event", "\"event\" IN ('translation', 'publication', 'revision')");
                    table.CheckConstraint("ck_publication_date_claim_event_type", "(\"event\" = 'translation' AND event_type = 'translation') OR (\"event\" IN ('publication', 'revision') AND event_type = 'edition_or_digital_input')");
                    table.CheckConstraint("ck_publication_date_claim_precision", "precision IS NULL OR precision IN ('year', 'decade', 'century', 'millennium')");
                    table.CheckConstraint("ck_publication_date_claim_source_expression", "source_expression <> ''");
                    table.CheckConstraint("ck_publication_date_claim_status", "status IN ('unassessed', 'widely_held', 'minority_view', 'disputed')");
                    table.CheckConstraint("ck_publication_date_claim_verification_level", "verification_level IN ('verified', 'verified_from_archive', 'reported_not_confirmed')");
                    table.CheckConstraint("ck_publication_date_claim_years", "(earliest_year IS NULL OR earliest_year BETWEEN -9999 AND 9999) AND (latest_year IS NULL OR latest_year BETWEEN -9999 AND 9999)");
                    table.ForeignKey(
                        name: "fk_publication_date_claim_publication_publication_id",
                        column: x => x.publication_id,
                        principalSchema: "public",
                        principalTable: "publication",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "publication_date_citation",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    bibliographic_reference_id = table.Column<Guid>(type: "uuid", nullable: false),
                    locator = table.Column<string>(type: "text", nullable: false),
                    quotation = table.Column<string>(type: "text", nullable: true),
                    position = table.Column<int>(type: "integer", nullable: false),
                    publication_date_claim_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_publication_date_citation", x => x.id);
                    table.CheckConstraint("ck_publication_date_citation_locator", "locator <> ''");
                    table.CheckConstraint("ck_publication_date_citation_position", "position >= 1");
                    table.CheckConstraint("ck_publication_date_citation_quotation", "quotation IS NULL OR char_length(quotation) BETWEEN 1 AND 300");
                    table.ForeignKey(
                        name: "fk_publication_date_citation_bibliographic_references_bibliogr",
                        column: x => x.bibliographic_reference_id,
                        principalSchema: "public",
                        principalTable: "bibliographic_reference",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_publication_date_citation_publication_date_claim_publicatio",
                        column: x => x.publication_date_claim_id,
                        principalSchema: "public",
                        principalTable: "publication_date_claim",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "publication_date_source_evidence",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    dataset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_url = table.Column<string>(type: "text", nullable: false),
                    locator = table.Column<string>(type: "text", nullable: false),
                    value = table.Column<string>(type: "text", nullable: false),
                    retrieved_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    sha256 = table.Column<string>(type: "text", nullable: true),
                    position = table.Column<int>(type: "integer", nullable: false),
                    publication_date_claim_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_publication_date_source_evidence", x => x.id);
                    table.CheckConstraint("ck_publication_date_source_evidence_locator", "locator <> ''");
                    table.CheckConstraint("ck_publication_date_source_evidence_position", "position >= 1");
                    table.CheckConstraint("ck_publication_date_source_evidence_sha256", "sha256 IS NULL OR sha256 ~ '^[0-9a-f]{64}$'");
                    table.CheckConstraint("ck_publication_date_source_evidence_source_url", "source_url ~ '^https?://'");
                    table.CheckConstraint("ck_publication_date_source_evidence_value", "char_length(\"value\") BETWEEN 1 AND 300");
                    table.ForeignKey(
                        name: "fk_publication_date_source_evidence_datasets_dataset_id",
                        column: x => x.dataset_id,
                        principalSchema: "public",
                        principalTable: "dataset",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_publication_date_source_evidence_publication_date_claim_pub",
                        column: x => x.publication_date_claim_id,
                        principalSchema: "public",
                        principalTable: "publication_date_claim",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "publication_date_status_citation",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    bibliographic_reference_id = table.Column<Guid>(type: "uuid", nullable: false),
                    locator = table.Column<string>(type: "text", nullable: false),
                    quotation = table.Column<string>(type: "text", nullable: true),
                    position = table.Column<int>(type: "integer", nullable: false),
                    publication_date_claim_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_publication_date_status_citation", x => x.id);
                    table.CheckConstraint("ck_publication_date_status_citation_locator", "locator <> ''");
                    table.CheckConstraint("ck_publication_date_status_citation_position", "position >= 1");
                    table.CheckConstraint("ck_publication_date_status_citation_quotation", "quotation IS NULL OR char_length(quotation) BETWEEN 1 AND 300");
                    table.ForeignKey(
                        name: "fk_publication_date_status_citation_bibliographic_references_b",
                        column: x => x.bibliographic_reference_id,
                        principalSchema: "public",
                        principalTable: "bibliographic_reference",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_publication_date_status_citation_publication_date_claim_pub",
                        column: x => x.publication_date_claim_id,
                        principalSchema: "public",
                        principalTable: "publication_date_claim",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_publication_date_citation_bibliographic_reference_id",
                schema: "public",
                table: "publication_date_citation",
                column: "bibliographic_reference_id");

            migrationBuilder.CreateIndex(
                name: "ix_publication_date_citation_publication_date_claim_id_position",
                schema: "public",
                table: "publication_date_citation",
                columns: new[] { "publication_date_claim_id", "position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_publication_date_claim_key",
                schema: "public",
                table: "publication_date_claim",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_publication_date_claim_publication_id",
                schema: "public",
                table: "publication_date_claim",
                column: "publication_id");

            migrationBuilder.CreateIndex(
                name: "ix_publication_date_source_evidence_dataset_id",
                schema: "public",
                table: "publication_date_source_evidence",
                column: "dataset_id");

            migrationBuilder.CreateIndex(
                name: "ix_publication_date_source_evidence_publication_date_claim_id_",
                schema: "public",
                table: "publication_date_source_evidence",
                columns: new[] { "publication_date_claim_id", "position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_publication_date_status_citation_bibliographic_reference_id",
                schema: "public",
                table: "publication_date_status_citation",
                column: "bibliographic_reference_id");

            migrationBuilder.CreateIndex(
                name: "ix_publication_date_status_citation_publication_date_claim_id_",
                schema: "public",
                table: "publication_date_status_citation",
                columns: new[] { "publication_date_claim_id", "position" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "publication_date_citation",
                schema: "public");

            migrationBuilder.DropTable(
                name: "publication_date_source_evidence",
                schema: "public");

            migrationBuilder.DropTable(
                name: "publication_date_status_citation",
                schema: "public");

            migrationBuilder.DropTable(
                name: "publication_date_claim",
                schema: "public");
        }
    }
}
