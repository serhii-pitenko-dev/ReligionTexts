using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ReligiousTexts.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// M12.1 (D-127): the functional analysis schemas of the one ReligionTexts database — <c>processing</c>,
    /// <c>embeddings</c> and <c>semantics</c> — for the M11 results. Additive: <c>public</c> is not changed, no
    /// extension is needed (vectors are <c>real[]</c>), and the tables start empty; the M11 data is loaded by the
    /// reviewed tooling in scripts/migration/m11-unify only after the owner approves the live migration.
    /// </summary>
    /// <remarks>
    /// Reviewed by hand after generation: only schema comments (Up) and dropping the three empty schemas (Down) were
    /// added. Down drops the analysis tables with any rows they hold; the authoritative copy of the M11 results stays
    /// in its own store until the owner retires it, so Down is a schema rollback, not a data rollback.
    /// </remarks>
    public partial class UnifiedAnalysisSchemas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "processing");

            migrationBuilder.EnsureSchema(
                name: "semantics");

            migrationBuilder.EnsureSchema(
                name: "embeddings");

            migrationBuilder.Sql(
                "COMMENT ON SCHEMA processing IS 'M12.1 (D-127): revisions and units admitted to analysis, their authorizations, runs and transfers. Refers to public; holds no text.';");
            migrationBuilder.Sql(
                "COMMENT ON SCHEMA embeddings IS 'M12.1 (D-127): encoding configurations, real[] vectors per configuration, and vector retrieval results. Derived data; holds no text.';");
            migrationBuilder.Sql(
                "COMMENT ON SCHEMA semantics IS 'M12.1 (D-127): contexts as ordered segment references, NLI pair judgments, relation methods, pools and proposed relations. Model output; holds no text.';");

            migrationBuilder.CreateTable(
                name: "analysis_import",
                schema: "processing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_key = table.Column<string>(type: "text", nullable: false),
                    source_system_identifier = table.Column<string>(type: "text", nullable: false),
                    source_schema_version = table.Column<int>(type: "integer", nullable: false),
                    manifest_sha256 = table.Column<string>(type: "text", nullable: false),
                    row_counts = table.Column<string>(type: "jsonb", nullable: false),
                    details = table.Column<string>(type: "jsonb", nullable: false),
                    imported_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_analysis_import", x => x.id);
                    table.CheckConstraint("ck_analysis_import_json", "jsonb_typeof(row_counts) = 'object' AND jsonb_typeof(details) = 'object'");
                    table.CheckConstraint("ck_analysis_import_manifest_sha256", "manifest_sha256 ~ '^[0-9a-f]{64}$'");
                    table.CheckConstraint("ck_analysis_import_source_key", "source_key ~ '^[a-z][a-z0-9_-]{0,62}$'");
                });

            migrationBuilder.CreateTable(
                name: "classifier_config",
                schema: "semantics",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    config_sha256 = table.Column<string>(type: "text", nullable: false),
                    model_key = table.Column<string>(type: "text", nullable: false),
                    model_repository = table.Column<string>(type: "text", nullable: false),
                    model_revision = table.Column<string>(type: "text", nullable: false),
                    license = table.Column<string>(type: "text", nullable: false),
                    labels = table.Column<string[]>(type: "text[]", nullable: false),
                    precision = table.Column<string>(type: "text", nullable: false),
                    max_sequence_length = table.Column<int>(type: "integer", nullable: false),
                    config = table.Column<string>(type: "jsonb", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_classifier_config", x => x.id);
                    table.CheckConstraint("ck_classifier_config_config", "jsonb_typeof(config) = 'object'");
                    table.CheckConstraint("ck_classifier_config_config_sha256", "config_sha256 ~ '^[0-9a-f]{64}$'");
                    table.CheckConstraint("ck_classifier_config_labels", "cardinality(labels) >= 2");
                    table.CheckConstraint("ck_classifier_config_max_sequence_length", "max_sequence_length >= 1");
                    table.CheckConstraint("ck_classifier_config_model_revision", "char_length(model_revision) >= 7");
                });

            migrationBuilder.CreateTable(
                name: "context_method",
                schema: "semantics",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    method_sha256 = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    @params = table.Column<string>(name: "params", type: "jsonb", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_context_method", x => x.id);
                    table.CheckConstraint("ck_context_method_method_sha256", "method_sha256 ~ '^[0-9a-f]{64}$'");
                    table.CheckConstraint("ck_context_method_params", "jsonb_typeof(params) = 'object'");
                });

            migrationBuilder.CreateTable(
                name: "encoding_config",
                schema: "embeddings",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    config_sha256 = table.Column<string>(type: "text", nullable: false),
                    model_key = table.Column<string>(type: "text", nullable: false),
                    model_repository = table.Column<string>(type: "text", nullable: false),
                    model_revision = table.Column<string>(type: "text", nullable: false),
                    dimension = table.Column<int>(type: "integer", nullable: false),
                    unit_kind = table.Column<string>(type: "text", nullable: false),
                    input_form = table.Column<string>(type: "text", nullable: false),
                    prompt = table.Column<string>(type: "text", nullable: false),
                    pooling = table.Column<string>(type: "text", nullable: false),
                    normalized = table.Column<bool>(type: "boolean", nullable: false),
                    precision = table.Column<string>(type: "text", nullable: false),
                    max_sequence_length = table.Column<int>(type: "integer", nullable: false),
                    config = table.Column<string>(type: "jsonb", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_encoding_config", x => x.id);
                    table.UniqueConstraint("ak_encoding_config_id_dimension_unit_kind", x => new { x.id, x.dimension, x.unit_kind });
                    table.CheckConstraint("ck_encoding_config_config", "jsonb_typeof(config) = 'object'");
                    table.CheckConstraint("ck_encoding_config_config_sha256", "config_sha256 ~ '^[0-9a-f]{64}$'");
                    table.CheckConstraint("ck_encoding_config_dimension", "dimension BETWEEN 1 AND 16000");
                    table.CheckConstraint("ck_encoding_config_max_sequence_length", "max_sequence_length >= 1");
                    table.CheckConstraint("ck_encoding_config_model_revision", "char_length(model_revision) >= 7");
                    table.CheckConstraint("ck_encoding_config_unit_kind", "unit_kind IN ('segment', 'context_span')");
                });

            migrationBuilder.CreateTable(
                name: "input_revision",
                schema: "processing",
                columns: table => new
                {
                    revision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    content_digest = table.Column<string>(type: "text", nullable: false),
                    segment_count = table.Column<int>(type: "integer", nullable: false),
                    scope_order = table.Column<int>(type: "integer", nullable: false),
                    admitted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_input_revision", x => x.revision_id);
                    table.CheckConstraint("ck_input_revision_content_digest", "content_digest ~ '^[0-9a-f]{64}$'");
                    table.CheckConstraint("ck_input_revision_scope_order", "scope_order >= 1");
                    table.CheckConstraint("ck_input_revision_segment_count", "segment_count >= 1");
                    table.ForeignKey(
                        name: "fk_input_revision_text_version_revision",
                        column: x => x.revision_id,
                        principalSchema: "public",
                        principalTable: "text_version_revision",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "retrieval_method",
                schema: "embeddings",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    method_sha256 = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    @params = table.Column<string>(name: "params", type: "jsonb", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_retrieval_method", x => x.id);
                    table.CheckConstraint("ck_retrieval_method_method_sha256", "method_sha256 ~ '^[0-9a-f]{64}$'");
                    table.CheckConstraint("ck_retrieval_method_params", "jsonb_typeof(params) = 'object'");
                });

            migrationBuilder.CreateTable(
                name: "relation_method",
                schema: "semantics",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    method_sha256 = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    context_method_id = table.Column<short>(type: "smallint", nullable: false),
                    classifier_config_id = table.Column<short>(type: "smallint", nullable: false),
                    @params = table.Column<string>(name: "params", type: "jsonb", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_relation_method", x => x.id);
                    table.CheckConstraint("ck_relation_method_method_sha256", "method_sha256 ~ '^[0-9a-f]{64}$'");
                    table.CheckConstraint("ck_relation_method_params", "jsonb_typeof(params) = 'object'");
                    table.ForeignKey(
                        name: "fk_relation_method_classifier_config",
                        column: x => x.classifier_config_id,
                        principalSchema: "semantics",
                        principalTable: "classifier_config",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_relation_method_context_method",
                        column: x => x.context_method_id,
                        principalSchema: "semantics",
                        principalTable: "context_method",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "analysis_unit",
                schema: "processing",
                columns: table => new
                {
                    segment_id = table.Column<long>(type: "bigint", nullable: false),
                    revision_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_analysis_unit", x => x.segment_id);
                    table.UniqueConstraint("ak_analysis_unit_segment_revision", x => new { x.segment_id, x.revision_id });
                    table.ForeignKey(
                        name: "fk_analysis_unit_input_revision",
                        column: x => x.revision_id,
                        principalSchema: "processing",
                        principalTable: "input_revision",
                        principalColumn: "revision_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_analysis_unit_segment",
                        columns: x => new { x.segment_id, x.revision_id },
                        principalSchema: "public",
                        principalTable: "segment",
                        principalColumns: new[] { "id", "revision_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "context_span",
                schema: "semantics",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    revision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    first_sequence = table.Column<int>(type: "integer", nullable: false),
                    last_sequence = table.Column<int>(type: "integer", nullable: false),
                    member_count = table.Column<int>(type: "integer", nullable: false),
                    input_sha256 = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_context_span", x => x.id);
                    table.UniqueConstraint("ak_context_span_id_revision", x => new { x.id, x.revision_id });
                    table.CheckConstraint("ck_context_span_input_sha256", "input_sha256 ~ '^[0-9a-f]{64}$'");
                    table.CheckConstraint("ck_context_span_member_count", "member_count = last_sequence - first_sequence + 1");
                    table.CheckConstraint("ck_context_span_range", "first_sequence >= 1 AND last_sequence >= first_sequence");
                    table.ForeignKey(
                        name: "fk_context_span_input_revision",
                        column: x => x.revision_id,
                        principalSchema: "processing",
                        principalTable: "input_revision",
                        principalColumn: "revision_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "input_authorization",
                schema: "processing",
                columns: table => new
                {
                    revision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    use = table.Column<string>(type: "text", nullable: false),
                    authorization_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_input_authorization", x => new { x.revision_id, x.use });
                    table.CheckConstraint("ck_input_authorization_use", "use IN ('local_storage', 'private_reading', 'public_display', 'redistribution', 'lexical_indexing', 'embeddings', 'llm_inference', 'model_training', 'commercial_use')");
                    table.ForeignKey(
                        name: "fk_input_authorization_input_revision",
                        column: x => x.revision_id,
                        principalSchema: "processing",
                        principalTable: "input_revision",
                        principalColumn: "revision_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_input_authorization_usage_authorization",
                        column: x => x.authorization_id,
                        principalSchema: "public",
                        principalTable: "usage_authorization",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "analysis_run",
                schema: "processing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    kind = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    encoding_config_id = table.Column<short>(type: "smallint", nullable: true),
                    retrieval_method_id = table.Column<short>(type: "smallint", nullable: true),
                    relation_method_id = table.Column<short>(type: "smallint", nullable: true),
                    started_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    finished_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    rows_planned = table.Column<int>(type: "integer", nullable: true),
                    rows_written = table.Column<int>(type: "integer", nullable: false),
                    details = table.Column<string>(type: "jsonb", nullable: false),
                    external_reference = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_analysis_run", x => x.id);
                    table.CheckConstraint("ck_analysis_run_details", "jsonb_typeof(details) = 'object'");
                    table.CheckConstraint("ck_analysis_run_finished_at", "(status <> 'running' OR finished_at IS NULL) AND (status NOT IN ('completed', 'failed') OR finished_at IS NOT NULL) AND (finished_at IS NULL OR finished_at >= started_at)");
                    table.CheckConstraint("ck_analysis_run_kind", "kind IN ('encode', 'retrieve', 'retrieve_context', 'judge', 'relate', 'neighbors')");
                    table.CheckConstraint("ck_analysis_run_rows", "rows_written >= 0 AND (rows_planned IS NULL OR rows_planned >= 0)");
                    table.CheckConstraint("ck_analysis_run_status", "status IN ('running', 'completed', 'failed', 'interrupted')");
                    table.CheckConstraint("ck_analysis_run_subject", "CASE kind WHEN 'encode' THEN encoding_config_id IS NOT NULL AND retrieval_method_id IS NULL AND relation_method_id IS NULL WHEN 'retrieve' THEN encoding_config_id IS NOT NULL AND retrieval_method_id IS NOT NULL AND relation_method_id IS NULL WHEN 'judge' THEN encoding_config_id IS NULL AND retrieval_method_id IS NULL AND relation_method_id IS NOT NULL ELSE encoding_config_id IS NOT NULL AND retrieval_method_id IS NULL AND relation_method_id IS NOT NULL END");
                    table.ForeignKey(
                        name: "fk_analysis_run_encoding_config",
                        column: x => x.encoding_config_id,
                        principalSchema: "embeddings",
                        principalTable: "encoding_config",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_analysis_run_relation_method",
                        column: x => x.relation_method_id,
                        principalSchema: "semantics",
                        principalTable: "relation_method",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_analysis_run_retrieval_method",
                        column: x => x.retrieval_method_id,
                        principalSchema: "embeddings",
                        principalTable: "retrieval_method",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "context_span_member",
                schema: "semantics",
                columns: table => new
                {
                    context_span_id = table.Column<long>(type: "bigint", nullable: false),
                    ordinal = table.Column<short>(type: "smallint", nullable: false),
                    segment_id = table.Column<long>(type: "bigint", nullable: false),
                    revision_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_context_span_member", x => new { x.context_span_id, x.ordinal });
                    table.CheckConstraint("ck_context_span_member_ordinal", "ordinal >= 1");
                    table.ForeignKey(
                        name: "fk_context_span_member_analysis_unit",
                        columns: x => new { x.segment_id, x.revision_id },
                        principalSchema: "processing",
                        principalTable: "analysis_unit",
                        principalColumns: new[] { "segment_id", "revision_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_context_span_member_context_span",
                        columns: x => new { x.context_span_id, x.revision_id },
                        principalSchema: "semantics",
                        principalTable: "context_span",
                        principalColumns: new[] { "id", "revision_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "unit_context",
                schema: "semantics",
                columns: table => new
                {
                    context_method_id = table.Column<short>(type: "smallint", nullable: false),
                    segment_id = table.Column<long>(type: "bigint", nullable: false),
                    revision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    context_span_id = table.Column<long>(type: "bigint", nullable: false),
                    units_before = table.Column<int>(type: "integer", nullable: false),
                    units_after = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_unit_context", x => new { x.context_method_id, x.segment_id });
                    table.CheckConstraint("ck_unit_context_sides", "units_before >= 0 AND units_after >= 0");
                    table.ForeignKey(
                        name: "fk_unit_context_analysis_unit",
                        columns: x => new { x.segment_id, x.revision_id },
                        principalSchema: "processing",
                        principalTable: "analysis_unit",
                        principalColumns: new[] { "segment_id", "revision_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_unit_context_context_method",
                        column: x => x.context_method_id,
                        principalSchema: "semantics",
                        principalTable: "context_method",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_unit_context_context_span",
                        columns: x => new { x.context_span_id, x.revision_id },
                        principalSchema: "semantics",
                        principalTable: "context_span",
                        principalColumns: new[] { "id", "revision_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "context_candidate",
                schema: "semantics",
                columns: table => new
                {
                    encoding_config_id = table.Column<short>(type: "smallint", nullable: false),
                    relation_method_id = table.Column<short>(type: "smallint", nullable: false),
                    source_segment_id = table.Column<long>(type: "bigint", nullable: false),
                    target_segment_id = table.Column<long>(type: "bigint", nullable: false),
                    target_work_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pool_rank = table.Column<short>(type: "smallint", nullable: false),
                    fused_score = table.Column<double>(type: "double precision", nullable: false),
                    verse_score = table.Column<double>(type: "double precision", nullable: false),
                    context_score = table.Column<double>(type: "double precision", nullable: false),
                    run_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_context_candidate", x => new { x.encoding_config_id, x.relation_method_id, x.source_segment_id, x.target_segment_id });
                    table.CheckConstraint("ck_context_candidate_pair", "source_segment_id <> target_segment_id");
                    table.CheckConstraint("ck_context_candidate_pool_rank", "pool_rank >= 1");
                    table.ForeignKey(
                        name: "fk_context_candidate_analysis_run",
                        column: x => x.run_id,
                        principalSchema: "processing",
                        principalTable: "analysis_run",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_context_candidate_encoding_config",
                        column: x => x.encoding_config_id,
                        principalSchema: "embeddings",
                        principalTable: "encoding_config",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_context_candidate_relation_method",
                        column: x => x.relation_method_id,
                        principalSchema: "semantics",
                        principalTable: "relation_method",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_context_candidate_source_unit",
                        column: x => x.source_segment_id,
                        principalSchema: "processing",
                        principalTable: "analysis_unit",
                        principalColumn: "segment_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_context_candidate_target_unit",
                        column: x => x.target_segment_id,
                        principalSchema: "processing",
                        principalTable: "analysis_unit",
                        principalColumn: "segment_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_context_candidate_work",
                        column: x => x.target_work_id,
                        principalSchema: "public",
                        principalTable: "work",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "context_embedding",
                schema: "embeddings",
                columns: table => new
                {
                    encoding_config_id = table.Column<short>(type: "smallint", nullable: false),
                    context_span_id = table.Column<long>(type: "bigint", nullable: false),
                    dimension = table.Column<int>(type: "integer", nullable: false),
                    unit_kind = table.Column<string>(type: "text", nullable: false, defaultValueSql: "'context_span'"),
                    embedding = table.Column<float[]>(type: "real[]", nullable: false),
                    run_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_context_embedding", x => new { x.encoding_config_id, x.context_span_id });
                    table.CheckConstraint("ck_context_embedding_unit_kind", "unit_kind = 'context_span'");
                    table.CheckConstraint("ck_context_embedding_vector", "array_ndims(embedding) = 1 AND cardinality(embedding) = dimension AND array_position(embedding, NULL) IS NULL AND NOT (embedding && ARRAY['NaN', 'Infinity', '-Infinity']::real[])");
                    table.ForeignKey(
                        name: "fk_context_embedding_analysis_run",
                        column: x => x.run_id,
                        principalSchema: "processing",
                        principalTable: "analysis_run",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_context_embedding_context_span",
                        column: x => x.context_span_id,
                        principalSchema: "semantics",
                        principalTable: "context_span",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_context_embedding_encoding_config",
                        columns: x => new { x.encoding_config_id, x.dimension, x.unit_kind },
                        principalSchema: "embeddings",
                        principalTable: "encoding_config",
                        principalColumns: new[] { "id", "dimension", "unit_kind" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pair_judgment",
                schema: "semantics",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    classifier_config_id = table.Column<short>(type: "smallint", nullable: false),
                    premise_context_method_id = table.Column<short>(type: "smallint", nullable: true),
                    premise_segment_id = table.Column<long>(type: "bigint", nullable: false),
                    hypothesis_segment_id = table.Column<long>(type: "bigint", nullable: false),
                    entailment = table.Column<float>(type: "real", nullable: false),
                    neutral = table.Column<float>(type: "real", nullable: false),
                    contradiction = table.Column<float>(type: "real", nullable: false),
                    run_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pair_judgment", x => x.id);
                    table.CheckConstraint("ck_pair_judgment_pair", "premise_segment_id <> hypothesis_segment_id");
                    table.CheckConstraint("ck_pair_judgment_probabilities", "entailment BETWEEN 0 AND 1 AND neutral BETWEEN 0 AND 1 AND contradiction BETWEEN 0 AND 1");
                    table.ForeignKey(
                        name: "fk_pair_judgment_analysis_run",
                        column: x => x.run_id,
                        principalSchema: "processing",
                        principalTable: "analysis_run",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_pair_judgment_classifier_config",
                        column: x => x.classifier_config_id,
                        principalSchema: "semantics",
                        principalTable: "classifier_config",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_pair_judgment_context_method",
                        column: x => x.premise_context_method_id,
                        principalSchema: "semantics",
                        principalTable: "context_method",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_pair_judgment_hypothesis_unit",
                        column: x => x.hypothesis_segment_id,
                        principalSchema: "processing",
                        principalTable: "analysis_unit",
                        principalColumn: "segment_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_pair_judgment_premise_unit",
                        column: x => x.premise_segment_id,
                        principalSchema: "processing",
                        principalTable: "analysis_unit",
                        principalColumn: "segment_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "passage_relation",
                schema: "semantics",
                columns: table => new
                {
                    encoding_config_id = table.Column<short>(type: "smallint", nullable: false),
                    relation_method_id = table.Column<short>(type: "smallint", nullable: false),
                    source_segment_id = table.Column<long>(type: "bigint", nullable: false),
                    target_segment_id = table.Column<long>(type: "bigint", nullable: false),
                    target_work_id = table.Column<Guid>(type: "uuid", nullable: false),
                    kind = table.Column<string>(type: "text", nullable: false),
                    rank = table.Column<short>(type: "smallint", nullable: false),
                    fused_score = table.Column<double>(type: "double precision", nullable: false),
                    verse_score = table.Column<double>(type: "double precision", nullable: false),
                    context_score = table.Column<double>(type: "double precision", nullable: false),
                    pool_rank = table.Column<short>(type: "smallint", nullable: false),
                    evidence = table.Column<string>(type: "jsonb", nullable: false),
                    run_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_passage_relation", x => new { x.encoding_config_id, x.relation_method_id, x.source_segment_id, x.target_segment_id });
                    table.CheckConstraint("ck_passage_relation_evidence", "jsonb_typeof(evidence) = 'object'");
                    table.CheckConstraint("ck_passage_relation_kind", "kind IN ('similar', 'opposite')");
                    table.CheckConstraint("ck_passage_relation_pair", "source_segment_id <> target_segment_id");
                    table.CheckConstraint("ck_passage_relation_pool_rank", "pool_rank >= 1");
                    table.CheckConstraint("ck_passage_relation_rank", "rank BETWEEN 1 AND 3");
                    table.ForeignKey(
                        name: "fk_passage_relation_analysis_run",
                        column: x => x.run_id,
                        principalSchema: "processing",
                        principalTable: "analysis_run",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_passage_relation_encoding_config",
                        column: x => x.encoding_config_id,
                        principalSchema: "embeddings",
                        principalTable: "encoding_config",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_passage_relation_relation_method",
                        column: x => x.relation_method_id,
                        principalSchema: "semantics",
                        principalTable: "relation_method",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_passage_relation_source_unit",
                        column: x => x.source_segment_id,
                        principalSchema: "processing",
                        principalTable: "analysis_unit",
                        principalColumn: "segment_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_passage_relation_target_unit",
                        column: x => x.target_segment_id,
                        principalSchema: "processing",
                        principalTable: "analysis_unit",
                        principalColumn: "segment_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_passage_relation_work",
                        column: x => x.target_work_id,
                        principalSchema: "public",
                        principalTable: "work",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "relation_source",
                schema: "semantics",
                columns: table => new
                {
                    encoding_config_id = table.Column<short>(type: "smallint", nullable: false),
                    relation_method_id = table.Column<short>(type: "smallint", nullable: false),
                    source_segment_id = table.Column<long>(type: "bigint", nullable: false),
                    similar_count = table.Column<int>(type: "integer", nullable: false),
                    opposite_count = table.Column<int>(type: "integer", nullable: false),
                    similar_examined = table.Column<int>(type: "integer", nullable: false),
                    opposite_examined = table.Column<int>(type: "integer", nullable: false),
                    run_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_relation_source", x => new { x.encoding_config_id, x.relation_method_id, x.source_segment_id });
                    table.CheckConstraint("ck_relation_source_counts", "similar_count BETWEEN 0 AND 3 AND opposite_count BETWEEN 0 AND 3");
                    table.CheckConstraint("ck_relation_source_examined", "similar_examined >= 0 AND opposite_examined >= 0");
                    table.ForeignKey(
                        name: "fk_relation_source_analysis_run",
                        column: x => x.run_id,
                        principalSchema: "processing",
                        principalTable: "analysis_run",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_relation_source_encoding_config",
                        column: x => x.encoding_config_id,
                        principalSchema: "embeddings",
                        principalTable: "encoding_config",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_relation_source_relation_method",
                        column: x => x.relation_method_id,
                        principalSchema: "semantics",
                        principalTable: "relation_method",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_relation_source_source_unit",
                        column: x => x.source_segment_id,
                        principalSchema: "processing",
                        principalTable: "analysis_unit",
                        principalColumn: "segment_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "segment_embedding",
                schema: "embeddings",
                columns: table => new
                {
                    encoding_config_id = table.Column<short>(type: "smallint", nullable: false),
                    segment_id = table.Column<long>(type: "bigint", nullable: false),
                    dimension = table.Column<int>(type: "integer", nullable: false),
                    unit_kind = table.Column<string>(type: "text", nullable: false, defaultValueSql: "'segment'"),
                    input_sha256 = table.Column<string>(type: "text", nullable: false),
                    embedding = table.Column<float[]>(type: "real[]", nullable: false),
                    run_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_segment_embedding", x => new { x.encoding_config_id, x.segment_id });
                    table.CheckConstraint("ck_segment_embedding_input_sha256", "input_sha256 ~ '^[0-9a-f]{64}$'");
                    table.CheckConstraint("ck_segment_embedding_unit_kind", "unit_kind = 'segment'");
                    table.CheckConstraint("ck_segment_embedding_vector", "array_ndims(embedding) = 1 AND cardinality(embedding) = dimension AND array_position(embedding, NULL) IS NULL AND NOT (embedding && ARRAY['NaN', 'Infinity', '-Infinity']::real[])");
                    table.ForeignKey(
                        name: "fk_segment_embedding_analysis_run",
                        column: x => x.run_id,
                        principalSchema: "processing",
                        principalTable: "analysis_run",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_segment_embedding_analysis_unit",
                        column: x => x.segment_id,
                        principalSchema: "processing",
                        principalTable: "analysis_unit",
                        principalColumn: "segment_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_segment_embedding_encoding_config",
                        columns: x => new { x.encoding_config_id, x.dimension, x.unit_kind },
                        principalSchema: "embeddings",
                        principalTable: "encoding_config",
                        principalColumns: new[] { "id", "dimension", "unit_kind" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "segment_neighbor",
                schema: "embeddings",
                columns: table => new
                {
                    encoding_config_id = table.Column<short>(type: "smallint", nullable: false),
                    source_segment_id = table.Column<long>(type: "bigint", nullable: false),
                    target_work_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rank_in_work = table.Column<short>(type: "smallint", nullable: false),
                    target_segment_id = table.Column<long>(type: "bigint", nullable: false),
                    score = table.Column<double>(type: "double precision", nullable: false),
                    run_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_segment_neighbor", x => new { x.encoding_config_id, x.source_segment_id, x.target_work_id, x.rank_in_work });
                    table.CheckConstraint("ck_segment_neighbor_rank_in_work", "rank_in_work BETWEEN 1 AND 3");
                    table.ForeignKey(
                        name: "fk_segment_neighbor_analysis_run",
                        column: x => x.run_id,
                        principalSchema: "processing",
                        principalTable: "analysis_run",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_segment_neighbor_encoding_config",
                        column: x => x.encoding_config_id,
                        principalSchema: "embeddings",
                        principalTable: "encoding_config",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_segment_neighbor_source_unit",
                        column: x => x.source_segment_id,
                        principalSchema: "processing",
                        principalTable: "analysis_unit",
                        principalColumn: "segment_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_segment_neighbor_target_unit",
                        column: x => x.target_segment_id,
                        principalSchema: "processing",
                        principalTable: "analysis_unit",
                        principalColumn: "segment_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_segment_neighbor_work",
                        column: x => x.target_work_id,
                        principalSchema: "public",
                        principalTable: "work",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "similarity_candidate",
                schema: "embeddings",
                columns: table => new
                {
                    encoding_config_id = table.Column<short>(type: "smallint", nullable: false),
                    retrieval_method_id = table.Column<short>(type: "smallint", nullable: false),
                    source_segment_id = table.Column<long>(type: "bigint", nullable: false),
                    target_segment_id = table.Column<long>(type: "bigint", nullable: false),
                    target_work_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rank_in_work = table.Column<short>(type: "smallint", nullable: false),
                    overall_rank = table.Column<short>(type: "smallint", nullable: true),
                    score = table.Column<double>(type: "double precision", nullable: false),
                    run_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_similarity_candidate", x => new { x.encoding_config_id, x.retrieval_method_id, x.source_segment_id, x.target_segment_id });
                    table.CheckConstraint("ck_similarity_candidate_pair", "source_segment_id <> target_segment_id");
                    table.CheckConstraint("ck_similarity_candidate_ranks", "rank_in_work >= 1 AND (overall_rank IS NULL OR overall_rank >= 1)");
                    table.ForeignKey(
                        name: "fk_similarity_candidate_analysis_run",
                        column: x => x.run_id,
                        principalSchema: "processing",
                        principalTable: "analysis_run",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_similarity_candidate_encoding_config",
                        column: x => x.encoding_config_id,
                        principalSchema: "embeddings",
                        principalTable: "encoding_config",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_similarity_candidate_retrieval_method",
                        column: x => x.retrieval_method_id,
                        principalSchema: "embeddings",
                        principalTable: "retrieval_method",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_similarity_candidate_source_unit",
                        column: x => x.source_segment_id,
                        principalSchema: "processing",
                        principalTable: "analysis_unit",
                        principalColumn: "segment_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_similarity_candidate_target_unit",
                        column: x => x.target_segment_id,
                        principalSchema: "processing",
                        principalTable: "analysis_unit",
                        principalColumn: "segment_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_similarity_candidate_work",
                        column: x => x.target_work_id,
                        principalSchema: "public",
                        principalTable: "work",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "similarity_candidate_source",
                schema: "embeddings",
                columns: table => new
                {
                    encoding_config_id = table.Column<short>(type: "smallint", nullable: false),
                    retrieval_method_id = table.Column<short>(type: "smallint", nullable: false),
                    source_segment_id = table.Column<long>(type: "bigint", nullable: false),
                    candidate_count = table.Column<int>(type: "integer", nullable: false),
                    run_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_similarity_candidate_source", x => new { x.encoding_config_id, x.retrieval_method_id, x.source_segment_id });
                    table.CheckConstraint("ck_similarity_candidate_source_count", "candidate_count >= 0");
                    table.ForeignKey(
                        name: "fk_similarity_candidate_source_analysis_run",
                        column: x => x.run_id,
                        principalSchema: "processing",
                        principalTable: "analysis_run",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_similarity_candidate_source_encoding_config",
                        column: x => x.encoding_config_id,
                        principalSchema: "embeddings",
                        principalTable: "encoding_config",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_similarity_candidate_source_retrieval_method",
                        column: x => x.retrieval_method_id,
                        principalSchema: "embeddings",
                        principalTable: "retrieval_method",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_similarity_candidate_source_unit",
                        column: x => x.source_segment_id,
                        principalSchema: "processing",
                        principalTable: "analysis_unit",
                        principalColumn: "segment_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "span_neighborhood",
                schema: "embeddings",
                columns: table => new
                {
                    context_encoding_config_id = table.Column<short>(type: "smallint", nullable: false),
                    context_method_id = table.Column<short>(type: "smallint", nullable: false),
                    context_span_id = table.Column<long>(type: "bigint", nullable: false),
                    k = table.Column<short>(type: "smallint", nullable: false),
                    mean_score = table.Column<double>(type: "double precision", nullable: false),
                    run_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_span_neighborhood", x => new { x.context_encoding_config_id, x.context_method_id, x.context_span_id });
                    table.CheckConstraint("ck_span_neighborhood_k", "k >= 1");
                    table.ForeignKey(
                        name: "fk_span_neighborhood_analysis_run",
                        column: x => x.run_id,
                        principalSchema: "processing",
                        principalTable: "analysis_run",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_span_neighborhood_context_method",
                        column: x => x.context_method_id,
                        principalSchema: "semantics",
                        principalTable: "context_method",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_span_neighborhood_context_span",
                        column: x => x.context_span_id,
                        principalSchema: "semantics",
                        principalTable: "context_span",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_span_neighborhood_encoding_config",
                        column: x => x.context_encoding_config_id,
                        principalSchema: "embeddings",
                        principalTable: "encoding_config",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_analysis_import_source_key",
                schema: "processing",
                table: "analysis_import",
                column: "source_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_analysis_run_encoding_config_id",
                schema: "processing",
                table: "analysis_run",
                column: "encoding_config_id");

            migrationBuilder.CreateIndex(
                name: "ix_analysis_run_relation_method_id",
                schema: "processing",
                table: "analysis_run",
                column: "relation_method_id");

            migrationBuilder.CreateIndex(
                name: "ix_analysis_run_retrieval_method_id",
                schema: "processing",
                table: "analysis_run",
                column: "retrieval_method_id");

            migrationBuilder.CreateIndex(
                name: "ix_analysis_unit_revision_id",
                schema: "processing",
                table: "analysis_unit",
                column: "revision_id");

            migrationBuilder.CreateIndex(
                name: "ix_classifier_config_config_sha256",
                schema: "semantics",
                table: "classifier_config",
                column: "config_sha256",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_classifier_config_model_key",
                schema: "semantics",
                table: "classifier_config",
                column: "model_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_context_candidate_relation_method_id",
                schema: "semantics",
                table: "context_candidate",
                column: "relation_method_id");

            migrationBuilder.CreateIndex(
                name: "ix_context_candidate_run_id",
                schema: "semantics",
                table: "context_candidate",
                column: "run_id");

            migrationBuilder.CreateIndex(
                name: "ix_context_candidate_source_segment_id",
                schema: "semantics",
                table: "context_candidate",
                column: "source_segment_id");

            migrationBuilder.CreateIndex(
                name: "ix_context_candidate_target_segment_id",
                schema: "semantics",
                table: "context_candidate",
                column: "target_segment_id");

            migrationBuilder.CreateIndex(
                name: "ix_context_candidate_target_work_id",
                schema: "semantics",
                table: "context_candidate",
                column: "target_work_id");

            migrationBuilder.CreateIndex(
                name: "ux_context_candidate_pool_rank",
                schema: "semantics",
                table: "context_candidate",
                columns: new[] { "encoding_config_id", "relation_method_id", "source_segment_id", "pool_rank" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_context_embedding_context_span_id",
                schema: "embeddings",
                table: "context_embedding",
                column: "context_span_id");

            migrationBuilder.CreateIndex(
                name: "ix_context_embedding_encoding_config_id_dimension_unit_kind",
                schema: "embeddings",
                table: "context_embedding",
                columns: new[] { "encoding_config_id", "dimension", "unit_kind" });

            migrationBuilder.CreateIndex(
                name: "ix_context_embedding_run_id",
                schema: "embeddings",
                table: "context_embedding",
                column: "run_id");

            migrationBuilder.CreateIndex(
                name: "ix_context_method_method_sha256",
                schema: "semantics",
                table: "context_method",
                column: "method_sha256",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_context_method_name",
                schema: "semantics",
                table: "context_method",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_context_span_range",
                schema: "semantics",
                table: "context_span",
                columns: new[] { "revision_id", "first_sequence", "last_sequence" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_context_span_member_context_span_id_revision_id",
                schema: "semantics",
                table: "context_span_member",
                columns: new[] { "context_span_id", "revision_id" });

            migrationBuilder.CreateIndex(
                name: "ix_context_span_member_segment_id_revision_id",
                schema: "semantics",
                table: "context_span_member",
                columns: new[] { "segment_id", "revision_id" });

            migrationBuilder.CreateIndex(
                name: "ux_context_span_member_segment",
                schema: "semantics",
                table: "context_span_member",
                columns: new[] { "context_span_id", "segment_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_encoding_config_config_sha256",
                schema: "embeddings",
                table: "encoding_config",
                column: "config_sha256",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_input_authorization_authorization_id",
                schema: "processing",
                table: "input_authorization",
                column: "authorization_id");

            migrationBuilder.CreateIndex(
                name: "ix_pair_judgment_hypothesis_segment_id",
                schema: "semantics",
                table: "pair_judgment",
                column: "hypothesis_segment_id");

            migrationBuilder.CreateIndex(
                name: "ix_pair_judgment_premise_context_method_id",
                schema: "semantics",
                table: "pair_judgment",
                column: "premise_context_method_id");

            migrationBuilder.CreateIndex(
                name: "ix_pair_judgment_premise_segment_id",
                schema: "semantics",
                table: "pair_judgment",
                column: "premise_segment_id");

            migrationBuilder.CreateIndex(
                name: "ix_pair_judgment_run_id",
                schema: "semantics",
                table: "pair_judgment",
                column: "run_id");

            migrationBuilder.CreateIndex(
                name: "ux_pair_judgment_pair",
                schema: "semantics",
                table: "pair_judgment",
                columns: new[] { "classifier_config_id", "premise_context_method_id", "premise_segment_id", "hypothesis_segment_id" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "ix_passage_relation_relation_method_id",
                schema: "semantics",
                table: "passage_relation",
                column: "relation_method_id");

            migrationBuilder.CreateIndex(
                name: "ix_passage_relation_run_id",
                schema: "semantics",
                table: "passage_relation",
                column: "run_id");

            migrationBuilder.CreateIndex(
                name: "ix_passage_relation_source_segment_id",
                schema: "semantics",
                table: "passage_relation",
                column: "source_segment_id");

            migrationBuilder.CreateIndex(
                name: "ix_passage_relation_target_segment_id",
                schema: "semantics",
                table: "passage_relation",
                column: "target_segment_id");

            migrationBuilder.CreateIndex(
                name: "ix_passage_relation_target_work_id",
                schema: "semantics",
                table: "passage_relation",
                column: "target_work_id");

            migrationBuilder.CreateIndex(
                name: "ux_passage_relation_rank",
                schema: "semantics",
                table: "passage_relation",
                columns: new[] { "encoding_config_id", "relation_method_id", "source_segment_id", "kind", "rank" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_relation_method_classifier_config_id",
                schema: "semantics",
                table: "relation_method",
                column: "classifier_config_id");

            migrationBuilder.CreateIndex(
                name: "ix_relation_method_context_method_id",
                schema: "semantics",
                table: "relation_method",
                column: "context_method_id");

            migrationBuilder.CreateIndex(
                name: "ix_relation_method_method_sha256",
                schema: "semantics",
                table: "relation_method",
                column: "method_sha256",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_relation_method_name",
                schema: "semantics",
                table: "relation_method",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_relation_source_relation_method_id",
                schema: "semantics",
                table: "relation_source",
                column: "relation_method_id");

            migrationBuilder.CreateIndex(
                name: "ix_relation_source_run_id",
                schema: "semantics",
                table: "relation_source",
                column: "run_id");

            migrationBuilder.CreateIndex(
                name: "ix_relation_source_source_segment_id",
                schema: "semantics",
                table: "relation_source",
                column: "source_segment_id");

            migrationBuilder.CreateIndex(
                name: "ix_retrieval_method_method_sha256",
                schema: "embeddings",
                table: "retrieval_method",
                column: "method_sha256",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_retrieval_method_name",
                schema: "embeddings",
                table: "retrieval_method",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_segment_embedding_encoding_config_id_dimension_unit_kind",
                schema: "embeddings",
                table: "segment_embedding",
                columns: new[] { "encoding_config_id", "dimension", "unit_kind" });

            migrationBuilder.CreateIndex(
                name: "ix_segment_embedding_run_id",
                schema: "embeddings",
                table: "segment_embedding",
                column: "run_id");

            migrationBuilder.CreateIndex(
                name: "ix_segment_embedding_segment_id",
                schema: "embeddings",
                table: "segment_embedding",
                column: "segment_id");

            migrationBuilder.CreateIndex(
                name: "ix_segment_neighbor_run_id",
                schema: "embeddings",
                table: "segment_neighbor",
                column: "run_id");

            migrationBuilder.CreateIndex(
                name: "ix_segment_neighbor_source_segment_id",
                schema: "embeddings",
                table: "segment_neighbor",
                column: "source_segment_id");

            migrationBuilder.CreateIndex(
                name: "ix_segment_neighbor_target_segment_id",
                schema: "embeddings",
                table: "segment_neighbor",
                column: "target_segment_id");

            migrationBuilder.CreateIndex(
                name: "ix_segment_neighbor_target_work_id",
                schema: "embeddings",
                table: "segment_neighbor",
                column: "target_work_id");

            migrationBuilder.CreateIndex(
                name: "ux_segment_neighbor_pair",
                schema: "embeddings",
                table: "segment_neighbor",
                columns: new[] { "encoding_config_id", "source_segment_id", "target_segment_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_similarity_candidate_retrieval_method_id",
                schema: "embeddings",
                table: "similarity_candidate",
                column: "retrieval_method_id");

            migrationBuilder.CreateIndex(
                name: "ix_similarity_candidate_run_id",
                schema: "embeddings",
                table: "similarity_candidate",
                column: "run_id");

            migrationBuilder.CreateIndex(
                name: "ix_similarity_candidate_source_segment_id",
                schema: "embeddings",
                table: "similarity_candidate",
                column: "source_segment_id");

            migrationBuilder.CreateIndex(
                name: "ix_similarity_candidate_target_segment_id",
                schema: "embeddings",
                table: "similarity_candidate",
                column: "target_segment_id");

            migrationBuilder.CreateIndex(
                name: "ix_similarity_candidate_target_work_id",
                schema: "embeddings",
                table: "similarity_candidate",
                column: "target_work_id");

            migrationBuilder.CreateIndex(
                name: "ux_similarity_candidate_overall_rank",
                schema: "embeddings",
                table: "similarity_candidate",
                columns: new[] { "encoding_config_id", "retrieval_method_id", "source_segment_id", "overall_rank" },
                unique: true,
                filter: "overall_rank IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ux_similarity_candidate_rank_in_work",
                schema: "embeddings",
                table: "similarity_candidate",
                columns: new[] { "encoding_config_id", "retrieval_method_id", "source_segment_id", "target_work_id", "rank_in_work" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_similarity_candidate_source_retrieval_method_id",
                schema: "embeddings",
                table: "similarity_candidate_source",
                column: "retrieval_method_id");

            migrationBuilder.CreateIndex(
                name: "ix_similarity_candidate_source_run_id",
                schema: "embeddings",
                table: "similarity_candidate_source",
                column: "run_id");

            migrationBuilder.CreateIndex(
                name: "ix_similarity_candidate_source_source_segment_id",
                schema: "embeddings",
                table: "similarity_candidate_source",
                column: "source_segment_id");

            migrationBuilder.CreateIndex(
                name: "ix_span_neighborhood_context_method_id",
                schema: "embeddings",
                table: "span_neighborhood",
                column: "context_method_id");

            migrationBuilder.CreateIndex(
                name: "ix_span_neighborhood_context_span_id",
                schema: "embeddings",
                table: "span_neighborhood",
                column: "context_span_id");

            migrationBuilder.CreateIndex(
                name: "ix_span_neighborhood_run_id",
                schema: "embeddings",
                table: "span_neighborhood",
                column: "run_id");

            migrationBuilder.CreateIndex(
                name: "ix_unit_context_context_span_id_revision_id",
                schema: "semantics",
                table: "unit_context",
                columns: new[] { "context_span_id", "revision_id" });

            migrationBuilder.CreateIndex(
                name: "ix_unit_context_segment_id_revision_id",
                schema: "semantics",
                table: "unit_context",
                columns: new[] { "segment_id", "revision_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "analysis_import",
                schema: "processing");

            migrationBuilder.DropTable(
                name: "context_candidate",
                schema: "semantics");

            migrationBuilder.DropTable(
                name: "context_embedding",
                schema: "embeddings");

            migrationBuilder.DropTable(
                name: "context_span_member",
                schema: "semantics");

            migrationBuilder.DropTable(
                name: "input_authorization",
                schema: "processing");

            migrationBuilder.DropTable(
                name: "pair_judgment",
                schema: "semantics");

            migrationBuilder.DropTable(
                name: "passage_relation",
                schema: "semantics");

            migrationBuilder.DropTable(
                name: "relation_source",
                schema: "semantics");

            migrationBuilder.DropTable(
                name: "segment_embedding",
                schema: "embeddings");

            migrationBuilder.DropTable(
                name: "segment_neighbor",
                schema: "embeddings");

            migrationBuilder.DropTable(
                name: "similarity_candidate",
                schema: "embeddings");

            migrationBuilder.DropTable(
                name: "similarity_candidate_source",
                schema: "embeddings");

            migrationBuilder.DropTable(
                name: "span_neighborhood",
                schema: "embeddings");

            migrationBuilder.DropTable(
                name: "unit_context",
                schema: "semantics");

            migrationBuilder.DropTable(
                name: "analysis_run",
                schema: "processing");

            migrationBuilder.DropTable(
                name: "analysis_unit",
                schema: "processing");

            migrationBuilder.DropTable(
                name: "context_span",
                schema: "semantics");

            migrationBuilder.DropTable(
                name: "encoding_config",
                schema: "embeddings");

            migrationBuilder.DropTable(
                name: "relation_method",
                schema: "semantics");

            migrationBuilder.DropTable(
                name: "retrieval_method",
                schema: "embeddings");

            migrationBuilder.DropTable(
                name: "input_revision",
                schema: "processing");

            migrationBuilder.DropTable(
                name: "classifier_config",
                schema: "semantics");

            migrationBuilder.DropTable(
                name: "context_method",
                schema: "semantics");

            // EF does not drop schemas it ensured. Without CASCADE: an object added outside this migration stops the
            // rollback instead of being dropped with the schema.
            migrationBuilder.Sql("DROP SCHEMA semantics;");
            migrationBuilder.Sql("DROP SCHEMA embeddings;");
            migrationBuilder.Sql("DROP SCHEMA processing;");
        }
    }
}
