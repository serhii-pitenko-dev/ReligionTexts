using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ReligiousTexts.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class WitnessRecordsAndRestatements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_usage_authorization_status",
                schema: "public",
                table: "usage_authorization");

            migrationBuilder.AddColumn<Guid>(
                name: "restates_id",
                schema: "public",
                table: "usage_authorization",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "superseded_at",
                schema: "public",
                table: "usage_authorization",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "witness_date_claim",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "text", nullable: false),
                    witness_id = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("pk_witness_date_claim", x => x.id);
                    table.CheckConstraint("ck_witness_date_claim_basis", "basis IN ('palaeographic', 'radiocarbon', 'colophon', 'internal_evidence', 'citation_by_later_authors', 'catalogue_statement', 'traditional_account', 'other')");
                    table.CheckConstraint("ck_witness_date_claim_claim_type", "claim_type IN ('traditional', 'scholarly', 'catalogue', 'bibliographic')");
                    table.CheckConstraint("ck_witness_date_claim_date_kind", "date_kind IN ('point', 'range', 'terminus_post_quem', 'terminus_ante_quem', 'unknown')");
                    table.CheckConstraint("ck_witness_date_claim_date_shape", "CASE date_kind WHEN 'point' THEN earliest_year IS NOT NULL AND latest_year IS NOT NULL AND precision IS NOT NULL AND (latest_year - earliest_year + 1) = CASE precision WHEN 'year' THEN 1 WHEN 'decade' THEN 10 WHEN 'century' THEN 100 WHEN 'millennium' THEN 1000 END WHEN 'range' THEN earliest_year IS NOT NULL AND latest_year IS NOT NULL AND precision IS NOT NULL AND (latest_year - earliest_year + 1) >= 2 AND (latest_year - earliest_year + 1) % CASE precision WHEN 'year' THEN 1 WHEN 'decade' THEN 10 WHEN 'century' THEN 100 WHEN 'millennium' THEN 1000 END = 0 AND (latest_year - earliest_year + 1) >= 2 * CASE precision WHEN 'year' THEN 1 WHEN 'decade' THEN 10 WHEN 'century' THEN 100 WHEN 'millennium' THEN 1000 END WHEN 'terminus_post_quem' THEN earliest_year IS NOT NULL AND latest_year IS NULL AND precision IS NOT NULL WHEN 'terminus_ante_quem' THEN earliest_year IS NULL AND latest_year IS NOT NULL AND precision IS NOT NULL WHEN 'unknown' THEN earliest_year IS NULL AND latest_year IS NULL AND precision IS NULL AND NOT circa ELSE false END");
                    table.CheckConstraint("ck_witness_date_claim_event_type", "event_type = 'witness_production'");
                    table.CheckConstraint("ck_witness_date_claim_precision", "precision IS NULL OR precision IN ('year', 'decade', 'century', 'millennium')");
                    table.CheckConstraint("ck_witness_date_claim_source_expression", "source_expression <> ''");
                    table.CheckConstraint("ck_witness_date_claim_status", "status IN ('unassessed', 'widely_held', 'minority_view', 'disputed')");
                    table.CheckConstraint("ck_witness_date_claim_verification_level", "verification_level IN ('verified', 'verified_from_archive', 'reported_not_confirmed')");
                    table.CheckConstraint("ck_witness_date_claim_years", "(earliest_year IS NULL OR earliest_year BETWEEN -9999 AND 9999) AND (latest_year IS NULL OR latest_year BETWEEN -9999 AND 9999)");
                    table.ForeignKey(
                        name: "fk_witness_date_claim_witness_witness_id",
                        column: x => x.witness_id,
                        principalSchema: "public",
                        principalTable: "witness",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "witness_holding",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "text", nullable: false),
                    witness_id = table.Column<Guid>(type: "uuid", nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false),
                    extent = table.Column<string>(type: "text", nullable: false),
                    institution = table.Column<string>(type: "text", nullable: false),
                    place = table.Column<string>(type: "text", nullable: false),
                    shelfmark = table.Column<string>(type: "text", nullable: true),
                    contents = table.Column<string>(type: "text", nullable: true),
                    verification_level = table.Column<string>(type: "text", nullable: false),
                    checked_on = table.Column<DateOnly>(type: "date", nullable: false),
                    verification_basis = table.Column<string>(type: "text", nullable: false),
                    decision_reference = table.Column<string>(type: "text", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_witness_holding", x => x.id);
                    table.CheckConstraint("ck_witness_holding_extent", "extent IN ('whole', 'part', 'fragment')");
                    table.CheckConstraint("ck_witness_holding_position", "position >= 1");
                    table.CheckConstraint("ck_witness_holding_text", "institution <> '' AND place <> '' AND (shelfmark IS NULL OR shelfmark <> '') AND (contents IS NULL OR contents <> '')");
                    table.CheckConstraint("ck_witness_holding_verification_level", "verification_level IN ('verified', 'verified_from_archive', 'reported_not_confirmed')");
                    table.ForeignKey(
                        name: "fk_witness_holding_witness_witness_id",
                        column: x => x.witness_id,
                        principalSchema: "public",
                        principalTable: "witness",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "witness_date_citation",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    bibliographic_reference_id = table.Column<Guid>(type: "uuid", nullable: false),
                    locator = table.Column<string>(type: "text", nullable: false),
                    quotation = table.Column<string>(type: "text", nullable: true),
                    position = table.Column<int>(type: "integer", nullable: false),
                    witness_date_claim_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_witness_date_citation", x => x.id);
                    table.CheckConstraint("ck_witness_date_citation_locator", "locator <> ''");
                    table.CheckConstraint("ck_witness_date_citation_position", "position >= 1");
                    table.CheckConstraint("ck_witness_date_citation_quotation", "quotation IS NULL OR char_length(quotation) BETWEEN 1 AND 300");
                    table.ForeignKey(
                        name: "fk_witness_date_citation_bibliographic_reference_bibliographic",
                        column: x => x.bibliographic_reference_id,
                        principalSchema: "public",
                        principalTable: "bibliographic_reference",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_witness_date_citation_witness_date_claim_witness_date_claim",
                        column: x => x.witness_date_claim_id,
                        principalSchema: "public",
                        principalTable: "witness_date_claim",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "witness_date_status_citation",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    bibliographic_reference_id = table.Column<Guid>(type: "uuid", nullable: false),
                    locator = table.Column<string>(type: "text", nullable: false),
                    quotation = table.Column<string>(type: "text", nullable: true),
                    position = table.Column<int>(type: "integer", nullable: false),
                    witness_date_claim_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_witness_date_status_citation", x => x.id);
                    table.CheckConstraint("ck_witness_date_status_citation_locator", "locator <> ''");
                    table.CheckConstraint("ck_witness_date_status_citation_position", "position >= 1");
                    table.CheckConstraint("ck_witness_date_status_citation_quotation", "quotation IS NULL OR char_length(quotation) BETWEEN 1 AND 300");
                    table.ForeignKey(
                        name: "fk_witness_date_status_citation_bibliographic_reference_biblio",
                        column: x => x.bibliographic_reference_id,
                        principalSchema: "public",
                        principalTable: "bibliographic_reference",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_witness_date_status_citation_witness_date_claim_witness_dat",
                        column: x => x.witness_date_claim_id,
                        principalSchema: "public",
                        principalTable: "witness_date_claim",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "witness_holding_citation",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    bibliographic_reference_id = table.Column<Guid>(type: "uuid", nullable: false),
                    locator = table.Column<string>(type: "text", nullable: false),
                    quotation = table.Column<string>(type: "text", nullable: true),
                    position = table.Column<int>(type: "integer", nullable: false),
                    witness_holding_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_witness_holding_citation", x => x.id);
                    table.CheckConstraint("ck_witness_holding_citation_locator", "locator <> ''");
                    table.CheckConstraint("ck_witness_holding_citation_position", "position >= 1");
                    table.CheckConstraint("ck_witness_holding_citation_quotation", "quotation IS NULL OR char_length(quotation) BETWEEN 1 AND 300");
                    table.ForeignKey(
                        name: "fk_witness_holding_citation_bibliographic_reference_bibliograp",
                        column: x => x.bibliographic_reference_id,
                        principalSchema: "public",
                        principalTable: "bibliographic_reference",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_witness_holding_citation_witness_holding_witness_holding_id",
                        column: x => x.witness_holding_id,
                        principalSchema: "public",
                        principalTable: "witness_holding",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_usage_authorization_restates_id",
                schema: "public",
                table: "usage_authorization",
                column: "restates_id",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_usage_authorization_status",
                schema: "public",
                table: "usage_authorization",
                sql: "status IN ('approved', 'refused', 'revoked', 'superseded')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_usage_authorization_superseded",
                schema: "public",
                table: "usage_authorization",
                sql: "(status = 'superseded') = (superseded_at IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "ix_witness_date_citation_bibliographic_reference_id",
                schema: "public",
                table: "witness_date_citation",
                column: "bibliographic_reference_id");

            migrationBuilder.CreateIndex(
                name: "ix_witness_date_citation_witness_date_claim_id_position",
                schema: "public",
                table: "witness_date_citation",
                columns: new[] { "witness_date_claim_id", "position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_witness_date_claim_key",
                schema: "public",
                table: "witness_date_claim",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_witness_date_claim_witness_id",
                schema: "public",
                table: "witness_date_claim",
                column: "witness_id");

            migrationBuilder.CreateIndex(
                name: "ix_witness_date_status_citation_bibliographic_reference_id",
                schema: "public",
                table: "witness_date_status_citation",
                column: "bibliographic_reference_id");

            migrationBuilder.CreateIndex(
                name: "ix_witness_date_status_citation_witness_date_claim_id_position",
                schema: "public",
                table: "witness_date_status_citation",
                columns: new[] { "witness_date_claim_id", "position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_witness_holding_key",
                schema: "public",
                table: "witness_holding",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_witness_holding_witness_id_position",
                schema: "public",
                table: "witness_holding",
                columns: new[] { "witness_id", "position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_witness_holding_citation_bibliographic_reference_id",
                schema: "public",
                table: "witness_holding_citation",
                column: "bibliographic_reference_id");

            migrationBuilder.CreateIndex(
                name: "ix_witness_holding_citation_witness_holding_id_position",
                schema: "public",
                table: "witness_holding_citation",
                columns: new[] { "witness_holding_id", "position" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_usage_authorization_usage_authorization_restates_id",
                schema: "public",
                table: "usage_authorization",
                column: "restates_id",
                principalSchema: "public",
                principalTable: "usage_authorization",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_usage_authorization_usage_authorization_restates_id",
                schema: "public",
                table: "usage_authorization");

            migrationBuilder.DropTable(
                name: "witness_date_citation",
                schema: "public");

            migrationBuilder.DropTable(
                name: "witness_date_status_citation",
                schema: "public");

            migrationBuilder.DropTable(
                name: "witness_holding_citation",
                schema: "public");

            migrationBuilder.DropTable(
                name: "witness_date_claim",
                schema: "public");

            migrationBuilder.DropTable(
                name: "witness_holding",
                schema: "public");

            migrationBuilder.DropIndex(
                name: "ix_usage_authorization_restates_id",
                schema: "public",
                table: "usage_authorization");

            migrationBuilder.DropCheckConstraint(
                name: "ck_usage_authorization_status",
                schema: "public",
                table: "usage_authorization");

            migrationBuilder.DropCheckConstraint(
                name: "ck_usage_authorization_superseded",
                schema: "public",
                table: "usage_authorization");

            migrationBuilder.DropColumn(
                name: "restates_id",
                schema: "public",
                table: "usage_authorization");

            migrationBuilder.DropColumn(
                name: "superseded_at",
                schema: "public",
                table: "usage_authorization");

            migrationBuilder.AddCheckConstraint(
                name: "ck_usage_authorization_status",
                schema: "public",
                table: "usage_authorization",
                sql: "status IN ('approved', 'refused', 'revoked')");
        }
    }
}
