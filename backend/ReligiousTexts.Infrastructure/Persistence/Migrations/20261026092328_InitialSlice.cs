using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ReligiousTexts.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialSlice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.CreateTable(
                name: "dataset",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    kind = table.Column<string>(type: "text", nullable: false),
                    distributor = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dataset", x => x.id);
                    table.CheckConstraint("ck_dataset_kind", "kind IN ('demonstration', 'source')");
                });

            migrationBuilder.CreateTable(
                name: "publication",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "text", nullable: false),
                    kind = table.Column<string>(type: "text", nullable: false),
                    title_as_published = table.Column<string>(type: "text", nullable: false),
                    translation_basis_kind = table.Column<string>(type: "text", nullable: true),
                    translation_basis_evidence = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_publication", x => x.id);
                    table.CheckConstraint("ck_publication_kind", "kind IN ('critical_edition', 'textform_edition', 'canonical_collection_edition', 'diplomatic_edition', 'translation_edition')");
                    table.CheckConstraint("ck_publication_translation_basis", "(kind = 'translation_edition') = (translation_basis_kind IS NOT NULL) AND (translation_basis_kind IS NULL) = (translation_basis_evidence IS NULL)");
                    table.CheckConstraint("ck_publication_translation_basis_kind", "translation_basis_kind IN ('unknown')");
                });

            migrationBuilder.CreateTable(
                name: "work",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_work", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "rights_evaluation",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dataset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    classification = table.Column<string>(type: "text", nullable: false),
                    licence = table.Column<string>(type: "text", nullable: false),
                    terms_url = table.Column<string>(type: "text", nullable: false),
                    terms_verbatim = table.Column<string>(type: "text", nullable: false),
                    evaluated_on = table.Column<DateOnly>(type: "date", nullable: false),
                    evaluator = table.Column<string>(type: "text", nullable: false),
                    notes = table.Column<string>(type: "text", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    superseded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_rights_evaluation", x => x.id);
                    table.CheckConstraint("ck_rights_evaluation_classification", "classification IN ('verified_suitable', 'conditionally_suitable', 'requires_clarification', 'excluded', 'not_suitable', 'insufficient_evidence')");
                    table.ForeignKey(
                        name: "fk_rights_evaluation_dataset_dataset_id",
                        column: x => x.dataset_id,
                        principalSchema: "public",
                        principalTable: "dataset",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "work_title",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    language = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    value = table.Column<string>(type: "text", nullable: false),
                    origin = table.Column<string>(type: "text", nullable: false),
                    work_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_work_title", x => x.id);
                    table.CheckConstraint("ck_work_title_origin", "origin IN ('source_provided', 'editorial')");
                    table.ForeignKey(
                        name: "fk_work_title_work_work_id",
                        column: x => x.work_id,
                        principalSchema: "public",
                        principalTable: "work",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "dataset_version",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dataset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    anchor_kind = table.Column<string>(type: "text", nullable: false),
                    anchor_value = table.Column<string>(type: "text", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    rights_evaluation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    terms_verified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dataset_version", x => x.id);
                    table.CheckConstraint("ck_dataset_version_anchor_kind", "anchor_kind IN ('commit_sha', 'release', 'last_modified', 'package_date')");
                    table.ForeignKey(
                        name: "fk_dataset_version_dataset_dataset_id",
                        column: x => x.dataset_id,
                        principalSchema: "public",
                        principalTable: "dataset",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_dataset_version_rights_evaluations_rights_evaluation_id",
                        column: x => x.rights_evaluation_id,
                        principalSchema: "public",
                        principalTable: "rights_evaluation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "usage_authorization",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dataset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rights_evaluation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    use = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    basis = table.Column<string>(type: "text", nullable: false),
                    decision_reference = table.Column<string>(type: "text", nullable: false),
                    decided_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    revocation_reason = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_usage_authorization", x => x.id);
                    table.CheckConstraint("ck_usage_authorization_basis", "basis IN ('owner_decision')");
                    table.CheckConstraint("ck_usage_authorization_revocation", "(status = 'revoked') = (revoked_at IS NOT NULL AND revocation_reason IS NOT NULL)");
                    table.CheckConstraint("ck_usage_authorization_status", "status IN ('approved', 'refused', 'revoked')");
                    table.CheckConstraint("ck_usage_authorization_use", "use IN ('local_storage', 'private_reading', 'public_display', 'redistribution', 'lexical_indexing', 'embeddings', 'llm_inference', 'model_training', 'commercial_use')");
                    table.ForeignKey(
                        name: "fk_usage_authorization_datasets_dataset_id",
                        column: x => x.dataset_id,
                        principalSchema: "public",
                        principalTable: "dataset",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_usage_authorization_rights_evaluation_rights_evaluation_id",
                        column: x => x.rights_evaluation_id,
                        principalSchema: "public",
                        principalTable: "rights_evaluation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "usage_decision",
                schema: "public",
                columns: table => new
                {
                    use = table.Column<string>(type: "text", nullable: false),
                    rights_evaluation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assessment = table.Column<string>(type: "text", nullable: false),
                    reason = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_usage_decision", x => new { x.rights_evaluation_id, x.use });
                    table.CheckConstraint("ck_usage_decision_assessment", "assessment IN ('allowed', 'allowed_non_commercial', 'allowed_share_alike', 'allowed_non_commercial_share_alike', 'allowed_verbatim_only', 'unknown', 'not_allowed', 'excluded')");
                    table.CheckConstraint("ck_usage_decision_use", "use IN ('local_storage', 'private_reading', 'public_display', 'redistribution', 'lexical_indexing', 'embeddings', 'llm_inference', 'model_training', 'commercial_use')");
                    table.ForeignKey(
                        name: "fk_usage_decision_rights_evaluation_rights_evaluation_id",
                        column: x => x.rights_evaluation_id,
                        principalSchema: "public",
                        principalTable: "rights_evaluation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "usage_verdict",
                schema: "public",
                columns: table => new
                {
                    dataset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    use = table.Column<string>(type: "text", nullable: false),
                    outcome = table.Column<string>(type: "text", nullable: false),
                    reason = table.Column<string>(type: "text", nullable: false),
                    rights_evaluation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    computed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_usage_verdict", x => new { x.dataset_id, x.use });
                    table.CheckConstraint("ck_usage_verdict_outcome", "outcome IN ('allowed', 'denied')");
                    table.CheckConstraint("ck_usage_verdict_use", "use IN ('local_storage', 'private_reading', 'public_display', 'redistribution', 'lexical_indexing', 'embeddings', 'llm_inference', 'model_training', 'commercial_use')");
                    table.ForeignKey(
                        name: "fk_usage_verdict_dataset_dataset_id",
                        column: x => x.dataset_id,
                        principalSchema: "public",
                        principalTable: "dataset",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_usage_verdict_rights_evaluation_rights_evaluation_id",
                        column: x => x.rights_evaluation_id,
                        principalSchema: "public",
                        principalTable: "rights_evaluation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "source_file",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dataset_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    storage_key = table.Column<string>(type: "text", nullable: false),
                    original_name = table.Column<string>(type: "text", nullable: false),
                    source_url = table.Column<string>(type: "text", nullable: false),
                    sha256 = table.Column<string>(type: "text", nullable: false),
                    size_bytes = table.Column<long>(type: "bigint", nullable: false),
                    media_type = table.Column<string>(type: "text", nullable: false),
                    retrieved_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_source_file", x => x.id);
                    table.CheckConstraint("ck_source_file_sha256", "sha256 ~ '^[0-9a-f]{64}$'");
                    table.CheckConstraint("ck_source_file_size_bytes", "size_bytes >= 0");
                    table.ForeignKey(
                        name: "fk_source_file_dataset_version_dataset_version_id",
                        column: x => x.dataset_version_id,
                        principalSchema: "public",
                        principalTable: "dataset_version",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "division",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    revision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ordinal = table.Column<int>(type: "integer", nullable: false),
                    label = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_division", x => x.id);
                    table.CheckConstraint("ck_division_ordinal", "ordinal >= 1");
                });

            migrationBuilder.CreateTable(
                name: "import_run",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dataset_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    configuration_key = table.Column<string>(type: "text", nullable: false),
                    configuration = table.Column<string>(type: "jsonb", nullable: false),
                    adapter_id = table.Column<string>(type: "text", nullable: false),
                    adapter_version = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    finished_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    revision_id = table.Column<Guid>(type: "uuid", nullable: true),
                    division_count = table.Column<int>(type: "integer", nullable: true),
                    segment_count = table.Column<int>(type: "integer", nullable: true),
                    message = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_import_run", x => x.id);
                    table.CheckConstraint("ck_import_run_finished_at", "(status = 'running') = (finished_at IS NULL)");
                    table.CheckConstraint("ck_import_run_result", "(status IN ('succeeded', 'unchanged')) = (revision_id IS NOT NULL) AND (status = 'succeeded') = (division_count IS NOT NULL AND segment_count IS NOT NULL)");
                    table.CheckConstraint("ck_import_run_status", "status IN ('running', 'succeeded', 'unchanged', 'failed', 'abandoned')");
                    table.ForeignKey(
                        name: "fk_import_run_dataset_versions_dataset_version_id",
                        column: x => x.dataset_version_id,
                        principalSchema: "public",
                        principalTable: "dataset_version",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "segment",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    revision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    division_id = table.Column<long>(type: "bigint", nullable: false),
                    seq = table.Column<int>(type: "integer", nullable: false),
                    segment_key = table.Column<string>(type: "text", nullable: false),
                    label = table.Column<string>(type: "text", nullable: true),
                    text = table.Column<string>(type: "text", nullable: false),
                    source_locator = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_segment", x => x.id);
                    table.CheckConstraint("ck_segment_seq", "seq >= 1");
                    table.ForeignKey(
                        name: "fk_segment_division_division_id",
                        column: x => x.division_id,
                        principalSchema: "public",
                        principalTable: "division",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "text_version",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "text", nullable: false),
                    work_id = table.Column<Guid>(type: "uuid", nullable: false),
                    publication_id = table.Column<Guid>(type: "uuid", nullable: false),
                    kind = table.Column<string>(type: "text", nullable: false),
                    language_tag = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    current_revision_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_text_version", x => x.id);
                    table.CheckConstraint("ck_text_version_kind", "kind IN ('edition', 'translation')");
                    table.ForeignKey(
                        name: "fk_text_version_publication_publication_id",
                        column: x => x.publication_id,
                        principalSchema: "public",
                        principalTable: "publication",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_text_version_works_work_id",
                        column: x => x.work_id,
                        principalSchema: "public",
                        principalTable: "work",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "text_version_revision",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    text_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dataset_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    import_run_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    content_digest = table.Column<string>(type: "text", nullable: true),
                    published_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_text_version_revision", x => x.id);
                    table.CheckConstraint("ck_text_version_revision_content_digest", "(status = 'importing') = (content_digest IS NULL) AND (content_digest IS NULL OR content_digest ~ '^[0-9a-f]{64}$')");
                    table.CheckConstraint("ck_text_version_revision_published_at", "(status = 'published') = (published_at IS NOT NULL)");
                    table.CheckConstraint("ck_text_version_revision_status", "status IN ('importing', 'validated', 'published')");
                    table.ForeignKey(
                        name: "fk_text_version_revision_dataset_versions_dataset_version_id",
                        column: x => x.dataset_version_id,
                        principalSchema: "public",
                        principalTable: "dataset_version",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_text_version_revision_import_runs_import_run_id",
                        column: x => x.import_run_id,
                        principalSchema: "public",
                        principalTable: "import_run",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_text_version_revision_text_version_text_version_id",
                        column: x => x.text_version_id,
                        principalSchema: "public",
                        principalTable: "text_version",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_dataset_key",
                schema: "public",
                table: "dataset",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_dataset_version_dataset_id_anchor_kind_anchor_value",
                schema: "public",
                table: "dataset_version",
                columns: new[] { "dataset_id", "anchor_kind", "anchor_value" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_dataset_version_rights_evaluation_id",
                schema: "public",
                table: "dataset_version",
                column: "rights_evaluation_id");

            migrationBuilder.CreateIndex(
                name: "ix_division_revision_id_ordinal",
                schema: "public",
                table: "division",
                columns: new[] { "revision_id", "ordinal" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_division_id_revision",
                schema: "public",
                table: "division",
                columns: new[] { "id", "revision_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_import_run_dataset_version_id",
                schema: "public",
                table: "import_run",
                column: "dataset_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_import_run_revision_id",
                schema: "public",
                table: "import_run",
                column: "revision_id");

            migrationBuilder.CreateIndex(
                name: "ux_import_run_running",
                schema: "public",
                table: "import_run",
                column: "configuration_key",
                unique: true,
                filter: "status = 'running'");

            migrationBuilder.CreateIndex(
                name: "ix_publication_key",
                schema: "public",
                table: "publication",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_rights_evaluation_current",
                schema: "public",
                table: "rights_evaluation",
                column: "dataset_id",
                unique: true,
                filter: "superseded_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_segment_division_id_seq",
                schema: "public",
                table: "segment",
                columns: new[] { "division_id", "seq" });

            migrationBuilder.CreateIndex(
                name: "ix_segment_revision_id_segment_key",
                schema: "public",
                table: "segment",
                columns: new[] { "revision_id", "segment_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_segment_revision_id_seq",
                schema: "public",
                table: "segment",
                columns: new[] { "revision_id", "seq" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_source_file_dataset_version_id_sha256",
                schema: "public",
                table: "source_file",
                columns: new[] { "dataset_version_id", "sha256" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_text_version_current_revision_id",
                schema: "public",
                table: "text_version",
                column: "current_revision_id");

            migrationBuilder.CreateIndex(
                name: "ix_text_version_key",
                schema: "public",
                table: "text_version",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_text_version_publication_id",
                schema: "public",
                table: "text_version",
                column: "publication_id");

            migrationBuilder.CreateIndex(
                name: "ix_text_version_work_id_language_tag",
                schema: "public",
                table: "text_version",
                columns: new[] { "work_id", "language_tag" });

            migrationBuilder.CreateIndex(
                name: "ix_text_version_revision_dataset_version_id",
                schema: "public",
                table: "text_version_revision",
                column: "dataset_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_text_version_revision_import_run_id",
                schema: "public",
                table: "text_version_revision",
                column: "import_run_id");

            migrationBuilder.CreateIndex(
                name: "ux_text_version_revision_id_text_version",
                schema: "public",
                table: "text_version_revision",
                columns: new[] { "id", "text_version_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_text_version_revision_in_progress",
                schema: "public",
                table: "text_version_revision",
                column: "text_version_id",
                unique: true,
                filter: "status IN ('importing', 'validated')");

            migrationBuilder.CreateIndex(
                name: "ux_text_version_revision_published",
                schema: "public",
                table: "text_version_revision",
                column: "text_version_id",
                unique: true,
                filter: "status = 'published'");

            migrationBuilder.CreateIndex(
                name: "ix_usage_authorization_rights_evaluation_id",
                schema: "public",
                table: "usage_authorization",
                column: "rights_evaluation_id");

            migrationBuilder.CreateIndex(
                name: "ux_usage_authorization_approved",
                schema: "public",
                table: "usage_authorization",
                columns: new[] { "dataset_id", "rights_evaluation_id", "use" },
                unique: true,
                filter: "status = 'approved'");

            migrationBuilder.CreateIndex(
                name: "ix_usage_verdict_allowed",
                schema: "public",
                table: "usage_verdict",
                columns: new[] { "use", "dataset_id" },
                filter: "outcome = 'allowed'");

            migrationBuilder.CreateIndex(
                name: "ix_usage_verdict_rights_evaluation_id",
                schema: "public",
                table: "usage_verdict",
                column: "rights_evaluation_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_key",
                schema: "public",
                table: "work",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_work_title_work_id_language_value",
                schema: "public",
                table: "work_title",
                columns: new[] { "work_id", "language", "value" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_division_revisions_revision_id",
                schema: "public",
                table: "division",
                column: "revision_id",
                principalSchema: "public",
                principalTable: "text_version_revision",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_import_run_text_version_revision_revision_id",
                schema: "public",
                table: "import_run",
                column: "revision_id",
                principalSchema: "public",
                principalTable: "text_version_revision",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_segment_revisions_revision_id",
                schema: "public",
                table: "segment",
                column: "revision_id",
                principalSchema: "public",
                principalTable: "text_version_revision",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_text_version_revisions_current_revision_id",
                schema: "public",
                table: "text_version",
                column: "current_revision_id",
                principalSchema: "public",
                principalTable: "text_version_revision",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            // Reviewed SQL beyond the EF Core model (M04 blueprint §8, PERSISTENCE_DESIGN §8). Kept here, not in the model:
            // composite foreign keys and constraint triggers.

            // A text version's current revision is one of its own revisions.
            migrationBuilder.Sql("""
                ALTER TABLE public.text_version
                    ADD CONSTRAINT fk_text_version_current_revision_same_version
                    FOREIGN KEY (current_revision_id, id)
                    REFERENCES public.text_version_revision (id, text_version_id) ON DELETE RESTRICT;
                """);

            // A segment's division belongs to the segment's revision.
            migrationBuilder.Sql("""
                ALTER TABLE public.segment
                    ADD CONSTRAINT fk_segment_division_same_revision
                    FOREIGN KEY (division_id, revision_id)
                    REFERENCES public.division (id, revision_id) ON DELETE RESTRICT;
                """);

            // Publication (I-06, TEXT_STORAGE_STRATEGY §9): when the transaction commits, a text version's current
            // revision must be published, and its dataset must have an allowed local-storage verdict.
            migrationBuilder.Sql("""
                CREATE FUNCTION public.check_text_version_current_revision() RETURNS trigger
                LANGUAGE plpgsql AS $$
                BEGIN
                    IF NEW.current_revision_id IS NOT NULL AND NOT EXISTS (
                        SELECT 1
                        FROM public.text_version_revision r
                        JOIN public.dataset_version v ON v.id = r.dataset_version_id
                        JOIN public.usage_verdict u
                            ON u.dataset_id = v.dataset_id AND u.use = 'local_storage' AND u.outcome = 'allowed'
                        WHERE r.id = NEW.current_revision_id AND r.status = 'published')
                    THEN
                        RAISE EXCEPTION 'Text version %: revision % is not published, or its dataset has no allowed local-storage verdict.',
                            NEW.key, NEW.current_revision_id
                            USING ERRCODE = 'check_violation';
                    END IF;
                    RETURN NULL;
                END
                $$;

                CREATE CONSTRAINT TRIGGER trg_text_version_current_revision
                    AFTER INSERT OR UPDATE OF current_revision_id ON public.text_version
                    DEFERRABLE INITIALLY DEFERRED
                    FOR EACH ROW EXECUTE FUNCTION public.check_text_version_current_revision();
                """);

            // Revision content is written only while the revision is being imported; afterwards it is immutable.
            migrationBuilder.Sql("""
                CREATE FUNCTION public.ensure_revision_importing() RETURNS trigger
                LANGUAGE plpgsql AS $$
                BEGIN
                    IF TG_OP <> 'INSERT' AND NOT EXISTS (
                        SELECT 1 FROM public.text_version_revision WHERE id = OLD.revision_id AND status = 'importing')
                    THEN
                        RAISE EXCEPTION '% on %: revision % is not being imported; its content is immutable.',
                            TG_OP, TG_TABLE_NAME, OLD.revision_id
                            USING ERRCODE = 'check_violation';
                    END IF;

                    IF TG_OP <> 'DELETE' AND NOT EXISTS (
                        SELECT 1 FROM public.text_version_revision WHERE id = NEW.revision_id AND status = 'importing')
                    THEN
                        RAISE EXCEPTION '% on %: revision % is not being imported; its content is immutable.',
                            TG_OP, TG_TABLE_NAME, NEW.revision_id
                            USING ERRCODE = 'check_violation';
                    END IF;

                    RETURN CASE WHEN TG_OP = 'DELETE' THEN OLD ELSE NEW END;
                END
                $$;

                CREATE TRIGGER trg_division_revision_importing
                    BEFORE INSERT OR UPDATE OR DELETE ON public.division
                    FOR EACH ROW EXECUTE FUNCTION public.ensure_revision_importing();

                CREATE TRIGGER trg_segment_revision_importing
                    BEFORE INSERT OR UPDATE OR DELETE ON public.segment
                    FOR EACH ROW EXECUTE FUNCTION public.ensure_revision_importing();
                """);

            // A published revision never changes and is never deleted (superseding is not implemented).
            migrationBuilder.Sql("""
                CREATE FUNCTION public.ensure_revision_not_published() RETURNS trigger
                LANGUAGE plpgsql AS $$
                BEGIN
                    IF OLD.status = 'published' THEN
                        RAISE EXCEPTION '% of published revision % is not allowed.', TG_OP, OLD.id
                            USING ERRCODE = 'check_violation';
                    END IF;

                    RETURN CASE WHEN TG_OP = 'DELETE' THEN OLD ELSE NEW END;
                END
                $$;

                CREATE TRIGGER trg_text_version_revision_published_immutable
                    BEFORE UPDATE OR DELETE ON public.text_version_revision
                    FOR EACH ROW EXECUTE FUNCTION public.ensure_revision_not_published();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP TRIGGER trg_text_version_revision_published_immutable ON public.text_version_revision;
                DROP FUNCTION public.ensure_revision_not_published();
                DROP TRIGGER trg_segment_revision_importing ON public.segment;
                DROP TRIGGER trg_division_revision_importing ON public.division;
                DROP FUNCTION public.ensure_revision_importing();
                DROP TRIGGER trg_text_version_current_revision ON public.text_version;
                DROP FUNCTION public.check_text_version_current_revision();
                ALTER TABLE public.segment DROP CONSTRAINT fk_segment_division_same_revision;
                ALTER TABLE public.text_version DROP CONSTRAINT fk_text_version_current_revision_same_version;
                """);

            migrationBuilder.DropForeignKey(
                name: "fk_dataset_version_dataset_dataset_id",
                schema: "public",
                table: "dataset_version");

            migrationBuilder.DropForeignKey(
                name: "fk_rights_evaluation_dataset_dataset_id",
                schema: "public",
                table: "rights_evaluation");

            migrationBuilder.DropForeignKey(
                name: "fk_dataset_version_rights_evaluations_rights_evaluation_id",
                schema: "public",
                table: "dataset_version");

            migrationBuilder.DropForeignKey(
                name: "fk_import_run_text_version_revision_revision_id",
                schema: "public",
                table: "import_run");

            migrationBuilder.DropForeignKey(
                name: "fk_text_version_revisions_current_revision_id",
                schema: "public",
                table: "text_version");

            migrationBuilder.DropTable(
                name: "segment",
                schema: "public");

            migrationBuilder.DropTable(
                name: "source_file",
                schema: "public");

            migrationBuilder.DropTable(
                name: "usage_authorization",
                schema: "public");

            migrationBuilder.DropTable(
                name: "usage_decision",
                schema: "public");

            migrationBuilder.DropTable(
                name: "usage_verdict",
                schema: "public");

            migrationBuilder.DropTable(
                name: "work_title",
                schema: "public");

            migrationBuilder.DropTable(
                name: "division",
                schema: "public");

            migrationBuilder.DropTable(
                name: "dataset",
                schema: "public");

            migrationBuilder.DropTable(
                name: "rights_evaluation",
                schema: "public");

            migrationBuilder.DropTable(
                name: "text_version_revision",
                schema: "public");

            migrationBuilder.DropTable(
                name: "import_run",
                schema: "public");

            migrationBuilder.DropTable(
                name: "text_version",
                schema: "public");

            migrationBuilder.DropTable(
                name: "dataset_version",
                schema: "public");

            migrationBuilder.DropTable(
                name: "publication",
                schema: "public");

            migrationBuilder.DropTable(
                name: "work",
                schema: "public");
        }
    }
}
