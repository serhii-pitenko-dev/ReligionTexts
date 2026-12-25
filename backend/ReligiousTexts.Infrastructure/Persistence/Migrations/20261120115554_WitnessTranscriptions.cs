using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ReligiousTexts.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class WitnessTranscriptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_text_version_kind",
                schema: "public",
                table: "text_version");

            migrationBuilder.DropCheckConstraint(
                name: "ck_segment_locator_set_method",
                schema: "public",
                table: "segment_locator_set");

            migrationBuilder.DropCheckConstraint(
                name: "ck_publication_kind",
                schema: "public",
                table: "publication");

            migrationBuilder.AddColumn<Guid>(
                name: "witness_id",
                schema: "public",
                table: "text_version",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "revision_coverage",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    revision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    kind = table.Column<string>(type: "text", nullable: false),
                    summary = table.Column<string>(type: "text", nullable: false),
                    details = table.Column<string>(type: "jsonb", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_revision_coverage", x => x.id);
                    table.CheckConstraint("ck_revision_coverage_details", "jsonb_typeof(details) = 'object'");
                    table.CheckConstraint("ck_revision_coverage_kind", "kind IN ('source_file', 'imported')");
                    table.ForeignKey(
                        name: "fk_revision_coverage_revisions_revision_id",
                        column: x => x.revision_id,
                        principalSchema: "public",
                        principalTable: "text_version_revision",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "witness",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "text", nullable: false),
                    siglum = table.Column<string>(type: "text", nullable: false),
                    siglum_system = table.Column<string>(type: "text", nullable: false),
                    designation = table.Column<string>(type: "text", nullable: false),
                    identity_basis = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_witness", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "witness_attestation",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    witness_id = table.Column<Guid>(type: "uuid", nullable: false),
                    work_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    locus = table.Column<string>(type: "text", nullable: false),
                    sort_key = table.Column<long>(type: "bigint", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    evidence_kind = table.Column<string>(type: "text", nullable: false),
                    review_state = table.Column<string>(type: "text", nullable: true),
                    rule = table.Column<string>(type: "text", nullable: false),
                    rule_version = table.Column<int>(type: "integer", nullable: false),
                    source_code = table.Column<string>(type: "text", nullable: false),
                    basis = table.Column<string>(type: "text", nullable: false),
                    segment_id = table.Column<long>(type: "bigint", nullable: true),
                    source_locator = table.Column<string>(type: "text", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_witness_attestation", x => x.id);
                    table.CheckConstraint("ck_witness_attestation_evidence_kind", "evidence_kind IN ('observation', 'inferred')");
                    table.CheckConstraint("ck_witness_attestation_review_state", "(evidence_kind = 'inferred') = (review_state IS NOT NULL)");
                    table.CheckConstraint("ck_witness_attestation_rule", "rule ~ '^[a-z][a-z0-9-]{0,63}$' AND rule_version >= 1");
                    table.CheckConstraint("ck_witness_attestation_sort_key", "sort_key >= 0");
                    table.CheckConstraint("ck_witness_attestation_status", "status IN ('present_in_surviving_text', 'absent_where_corresponding_text_survives', 'physically_missing_or_damaged', 'outside_manuscript_coverage', 'insufficient_evidence')");
                    table.ForeignKey(
                        name: "fk_witness_attestation_segment_segment_id",
                        column: x => x.segment_id,
                        principalSchema: "public",
                        principalTable: "segment",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_witness_attestation_text_version_revision_revision_id",
                        column: x => x.revision_id,
                        principalSchema: "public",
                        principalTable: "text_version_revision",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_witness_attestation_witnesses_witness_id",
                        column: x => x.witness_id,
                        principalSchema: "public",
                        principalTable: "witness",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_witness_attestation_work_work_id",
                        column: x => x.work_id,
                        principalSchema: "public",
                        principalTable: "work",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_text_version_witness_id",
                schema: "public",
                table: "text_version",
                column: "witness_id");

            migrationBuilder.AddCheckConstraint(
                name: "ck_text_version_kind",
                schema: "public",
                table: "text_version",
                sql: "kind IN ('edition', 'translation', 'transcription')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_text_version_witness",
                schema: "public",
                table: "text_version",
                sql: "(kind = 'transcription') = (witness_id IS NOT NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_segment_locator_set_method",
                schema: "public",
                table: "segment_locator_set",
                sql: "method IN ('usfx_bcv', 'verse_number', 'mes_reference')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_publication_kind",
                schema: "public",
                table: "publication",
                sql: "kind IN ('critical_edition', 'textform_edition', 'canonical_collection_edition', 'diplomatic_edition', 'translation_edition', 'transcription_set')");

            migrationBuilder.CreateIndex(
                name: "ix_revision_coverage_revision_id_kind",
                schema: "public",
                table: "revision_coverage",
                columns: new[] { "revision_id", "kind" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_witness_key",
                schema: "public",
                table: "witness",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_witness_siglum_system_siglum",
                schema: "public",
                table: "witness",
                columns: new[] { "siglum_system", "siglum" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_witness_attestation_revision_id_locus",
                schema: "public",
                table: "witness_attestation",
                columns: new[] { "revision_id", "locus" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_witness_attestation_segment_id",
                schema: "public",
                table: "witness_attestation",
                column: "segment_id");

            migrationBuilder.CreateIndex(
                name: "ix_witness_attestation_witness_id",
                schema: "public",
                table: "witness_attestation",
                column: "witness_id");

            migrationBuilder.CreateIndex(
                name: "ix_witness_attestation_work_id_sort_key",
                schema: "public",
                table: "witness_attestation",
                columns: new[] { "work_id", "sort_key" });

            migrationBuilder.AddForeignKey(
                name: "fk_text_version_witnesses_witness_id",
                schema: "public",
                table: "text_version",
                column: "witness_id",
                principalSchema: "public",
                principalTable: "witness",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_text_version_witnesses_witness_id",
                schema: "public",
                table: "text_version");

            migrationBuilder.DropTable(
                name: "revision_coverage",
                schema: "public");

            migrationBuilder.DropTable(
                name: "witness_attestation",
                schema: "public");

            migrationBuilder.DropTable(
                name: "witness",
                schema: "public");

            migrationBuilder.DropIndex(
                name: "ix_text_version_witness_id",
                schema: "public",
                table: "text_version");

            migrationBuilder.DropCheckConstraint(
                name: "ck_text_version_kind",
                schema: "public",
                table: "text_version");

            migrationBuilder.DropCheckConstraint(
                name: "ck_text_version_witness",
                schema: "public",
                table: "text_version");

            migrationBuilder.DropCheckConstraint(
                name: "ck_segment_locator_set_method",
                schema: "public",
                table: "segment_locator_set");

            migrationBuilder.DropCheckConstraint(
                name: "ck_publication_kind",
                schema: "public",
                table: "publication");

            migrationBuilder.DropColumn(
                name: "witness_id",
                schema: "public",
                table: "text_version");

            migrationBuilder.AddCheckConstraint(
                name: "ck_text_version_kind",
                schema: "public",
                table: "text_version",
                sql: "kind IN ('edition', 'translation')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_segment_locator_set_method",
                schema: "public",
                table: "segment_locator_set",
                sql: "method IN ('usfx_bcv', 'verse_number')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_publication_kind",
                schema: "public",
                table: "publication",
                sql: "kind IN ('critical_edition', 'textform_edition', 'canonical_collection_edition', 'diplomatic_edition', 'translation_edition')");
        }
    }
}
