using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ReligiousTexts.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ImportJobs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_text_version_revision_content_digest",
                schema: "public",
                table: "text_version_revision");

            migrationBuilder.DropCheckConstraint(
                name: "ck_text_version_revision_published_at",
                schema: "public",
                table: "text_version_revision");

            migrationBuilder.DropCheckConstraint(
                name: "ck_text_version_revision_status",
                schema: "public",
                table: "text_version_revision");

            migrationBuilder.AddColumn<string>(
                name: "discard_reason",
                schema: "public",
                table: "text_version_revision",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "publication_decision",
                schema: "public",
                table: "text_version_revision",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "superseded_at",
                schema: "public",
                table: "text_version_revision",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "supersedes_revision_id",
                schema: "public",
                table: "text_version_revision",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "attempt",
                schema: "public",
                table: "import_run",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "import_job_id",
                schema: "public",
                table: "import_run",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "import_job",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    profile_key = table.Column<string>(type: "text", nullable: false),
                    dataset_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    idempotency_key = table.Column<string>(type: "text", nullable: false),
                    configuration = table.Column<string>(type: "jsonb", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    outcome = table.Column<string>(type: "text", nullable: true),
                    phase = table.Column<string>(type: "text", nullable: false),
                    attempts = table.Column<int>(type: "integer", nullable: false),
                    max_attempts = table.Column<int>(type: "integer", nullable: false),
                    lease_owner = table.Column<string>(type: "text", nullable: true),
                    lease_token = table.Column<Guid>(type: "uuid", nullable: true),
                    lease_expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    heartbeat_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    next_attempt_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    cancel_requested_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    cancel_reason = table.Column<string>(type: "text", nullable: true),
                    progress_done = table.Column<int>(type: "integer", nullable: true),
                    progress_total = table.Column<int>(type: "integer", nullable: true),
                    revision_id = table.Column<Guid>(type: "uuid", nullable: true),
                    last_error_kind = table.Column<string>(type: "text", nullable: true),
                    last_error = table.Column<string>(type: "text", nullable: true),
                    requested_by = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    finished_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_import_job", x => x.id);
                    table.CheckConstraint("ck_import_job_attempts", "attempts >= 0 AND max_attempts BETWEEN 1 AND 10 AND attempts <= max_attempts");
                    table.CheckConstraint("ck_import_job_finished_at", "(status IN ('succeeded', 'failed', 'cancelled')) = (finished_at IS NOT NULL)");
                    table.CheckConstraint("ck_import_job_idempotency_key", "idempotency_key ~ '^[0-9a-f]{64}$'");
                    table.CheckConstraint("ck_import_job_last_error_kind", "last_error_kind IS NULL OR last_error_kind IN ('retryable', 'permanent', 'lease_lost', 'timed_out', 'cancelled')");
                    table.CheckConstraint("ck_import_job_lease", "(status = 'running') = (lease_token IS NOT NULL) AND (lease_token IS NULL) = (lease_owner IS NULL) AND (lease_token IS NULL) = (lease_expires_at IS NULL)");
                    table.CheckConstraint("ck_import_job_outcome", "outcome IS NULL OR outcome IN ('published', 'unchanged', 'held')");
                    table.CheckConstraint("ck_import_job_outcome_status", "(status = 'succeeded') = (outcome IS NOT NULL)");
                    table.CheckConstraint("ck_import_job_phase", "phase IN ('queued', 'preparing', 'parsing', 'writing', 'validating', 'publishing', 'done')");
                    table.CheckConstraint("ck_import_job_progress", "progress_done IS NULL OR (progress_done >= 0 AND (progress_total IS NULL OR progress_done <= progress_total))");
                    table.CheckConstraint("ck_import_job_status", "status IN ('queued', 'running', 'succeeded', 'failed', 'cancelled')");
                    table.ForeignKey(
                        name: "fk_import_job_dataset_versions_dataset_version_id",
                        column: x => x.dataset_version_id,
                        principalSchema: "public",
                        principalTable: "dataset_version",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_import_job_text_version_revision_revision_id",
                        column: x => x.revision_id,
                        principalSchema: "public",
                        principalTable: "text_version_revision",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "import_job_event",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    import_job_id = table.Column<Guid>(type: "uuid", nullable: false),
                    at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    kind = table.Column<string>(type: "text", nullable: false),
                    attempt = table.Column<int>(type: "integer", nullable: true),
                    worker = table.Column<string>(type: "text", nullable: true),
                    detail = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_import_job_event", x => x.id);
                    table.CheckConstraint("ck_import_job_event_attempt", "attempt IS NULL OR attempt >= 1");
                    table.CheckConstraint("ck_import_job_event_kind", "kind IN ('enqueued', 'claimed', 'reclaimed', 'checkpoint', 'partial_discarded', 'retry_scheduled', 'succeeded', 'failed', 'cancel_requested', 'cancelled', 'lease_lost', 'recovered')");
                    table.ForeignKey(
                        name: "fk_import_job_event_import_job_import_job_id",
                        column: x => x.import_job_id,
                        principalSchema: "public",
                        principalTable: "import_job",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.AddCheckConstraint(
                name: "ck_text_version_revision_content_digest",
                schema: "public",
                table: "text_version_revision",
                sql: "(status <> 'importing' OR content_digest IS NULL) AND (status NOT IN ('validated', 'published', 'superseded') OR content_digest IS NOT NULL) AND (content_digest IS NULL OR content_digest ~ '^[0-9a-f]{64}$')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_text_version_revision_discard_reason",
                schema: "public",
                table: "text_version_revision",
                sql: "(status = 'discarded') = (discard_reason IS NOT NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_text_version_revision_published_at",
                schema: "public",
                table: "text_version_revision",
                sql: "(status IN ('published', 'superseded')) = (published_at IS NOT NULL) AND (status = 'superseded') = (superseded_at IS NOT NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_text_version_revision_status",
                schema: "public",
                table: "text_version_revision",
                sql: "status IN ('importing', 'validated', 'published', 'superseded', 'discarded')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_text_version_revision_supersedes",
                schema: "public",
                table: "text_version_revision",
                sql: "(supersedes_revision_id IS NULL) = (publication_decision IS NULL) AND (supersedes_revision_id IS NULL OR status IN ('published', 'superseded')) AND (supersedes_revision_id IS NULL OR supersedes_revision_id <> id)");

            migrationBuilder.CreateIndex(
                name: "ux_import_run_job_attempt",
                schema: "public",
                table: "import_run",
                columns: new[] { "import_job_id", "attempt" },
                unique: true,
                filter: "import_job_id IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "ck_import_run_job_attempt",
                schema: "public",
                table: "import_run",
                sql: "(import_job_id IS NULL) = (attempt IS NULL) AND (attempt IS NULL OR attempt >= 1)");

            migrationBuilder.CreateIndex(
                name: "ix_import_job_claim",
                schema: "public",
                table: "import_job",
                columns: new[] { "status", "next_attempt_at" },
                filter: "status IN ('queued', 'running')");

            migrationBuilder.CreateIndex(
                name: "ix_import_job_dataset_version_id",
                schema: "public",
                table: "import_job",
                column: "dataset_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_import_job_idempotency_key",
                schema: "public",
                table: "import_job",
                column: "idempotency_key");

            migrationBuilder.CreateIndex(
                name: "ix_import_job_revision_id",
                schema: "public",
                table: "import_job",
                column: "revision_id");

            migrationBuilder.CreateIndex(
                name: "ux_import_job_active_profile",
                schema: "public",
                table: "import_job",
                column: "profile_key",
                unique: true,
                filter: "status IN ('queued', 'running')");

            migrationBuilder.CreateIndex(
                name: "ix_import_job_event_import_job_id_id",
                schema: "public",
                table: "import_job_event",
                columns: new[] { "import_job_id", "id" });

            migrationBuilder.AddForeignKey(
                name: "fk_import_run_import_job_import_job_id",
                schema: "public",
                table: "import_run",
                column: "import_job_id",
                principalSchema: "public",
                principalTable: "import_job",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            // Reviewed SQL beyond the EF Core model (M08, Bridge run 20261116-001; as in InitialSlice: composite foreign keys
            // and triggers).

            // A revision replaces only a revision of its own text version.
            migrationBuilder.Sql("""
                ALTER TABLE public.text_version_revision
                    ADD CONSTRAINT fk_text_version_revision_supersedes_same_version
                    FOREIGN KEY (supersedes_revision_id, text_version_id)
                    REFERENCES public.text_version_revision (id, text_version_id) ON DELETE RESTRICT;
                CREATE INDEX ix_text_version_revision_supersedes_revision_id
                    ON public.text_version_revision (supersedes_revision_id) WHERE supersedes_revision_id IS NOT NULL;
                """);

            // Published, superseded and discarded revisions never change and are never deleted, with one exception: a
            // published revision becomes superseded (status and superseded_at only, every other column unchanged) when an
            // owner decision publishes its replacement. Content stays immutable through trg_*_revision_importing.
            migrationBuilder.Sql("""
                CREATE OR REPLACE FUNCTION public.ensure_revision_not_published() RETURNS trigger
                LANGUAGE plpgsql AS $$
                BEGIN
                    IF OLD.status IN ('published', 'superseded', 'discarded') THEN
                        IF TG_OP = 'UPDATE' AND OLD.status = 'published' AND NEW.status = 'superseded'
                            AND (to_jsonb(NEW) - 'status' - 'superseded_at') = (to_jsonb(OLD) - 'status' - 'superseded_at')
                        THEN
                            RETURN NEW;
                        END IF;

                        RAISE EXCEPTION '% of % revision % is not allowed.', TG_OP, OLD.status, OLD.id
                            USING ERRCODE = 'check_violation';
                    END IF;

                    RETURN CASE WHEN TG_OP = 'DELETE' THEN OLD ELSE NEW END;
                END
                $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Restores the InitialSlice function. Rolling back is valid only while no revision is superseded or discarded and
            // no import job exists (the checks below would fail, and job history would be dropped); otherwise restore the
            // pre-upgrade backup instead (runbook).
            migrationBuilder.Sql("""
                CREATE OR REPLACE FUNCTION public.ensure_revision_not_published() RETURNS trigger
                LANGUAGE plpgsql AS $$
                BEGIN
                    IF OLD.status = 'published' THEN
                        RAISE EXCEPTION '% of published revision % is not allowed.', TG_OP, OLD.id
                            USING ERRCODE = 'check_violation';
                    END IF;

                    RETURN CASE WHEN TG_OP = 'DELETE' THEN OLD ELSE NEW END;
                END
                $$;

                DROP INDEX public.ix_text_version_revision_supersedes_revision_id;
                ALTER TABLE public.text_version_revision DROP CONSTRAINT fk_text_version_revision_supersedes_same_version;
                """);

            migrationBuilder.DropForeignKey(
                name: "fk_import_run_import_job_import_job_id",
                schema: "public",
                table: "import_run");

            migrationBuilder.DropTable(
                name: "import_job_event",
                schema: "public");

            migrationBuilder.DropTable(
                name: "import_job",
                schema: "public");

            migrationBuilder.DropCheckConstraint(
                name: "ck_text_version_revision_content_digest",
                schema: "public",
                table: "text_version_revision");

            migrationBuilder.DropCheckConstraint(
                name: "ck_text_version_revision_discard_reason",
                schema: "public",
                table: "text_version_revision");

            migrationBuilder.DropCheckConstraint(
                name: "ck_text_version_revision_published_at",
                schema: "public",
                table: "text_version_revision");

            migrationBuilder.DropCheckConstraint(
                name: "ck_text_version_revision_status",
                schema: "public",
                table: "text_version_revision");

            migrationBuilder.DropCheckConstraint(
                name: "ck_text_version_revision_supersedes",
                schema: "public",
                table: "text_version_revision");

            migrationBuilder.DropIndex(
                name: "ux_import_run_job_attempt",
                schema: "public",
                table: "import_run");

            migrationBuilder.DropCheckConstraint(
                name: "ck_import_run_job_attempt",
                schema: "public",
                table: "import_run");

            migrationBuilder.DropColumn(
                name: "discard_reason",
                schema: "public",
                table: "text_version_revision");

            migrationBuilder.DropColumn(
                name: "publication_decision",
                schema: "public",
                table: "text_version_revision");

            migrationBuilder.DropColumn(
                name: "superseded_at",
                schema: "public",
                table: "text_version_revision");

            migrationBuilder.DropColumn(
                name: "supersedes_revision_id",
                schema: "public",
                table: "text_version_revision");

            migrationBuilder.DropColumn(
                name: "attempt",
                schema: "public",
                table: "import_run");

            migrationBuilder.DropColumn(
                name: "import_job_id",
                schema: "public",
                table: "import_run");

            migrationBuilder.AddCheckConstraint(
                name: "ck_text_version_revision_content_digest",
                schema: "public",
                table: "text_version_revision",
                sql: "(status = 'importing') = (content_digest IS NULL) AND (content_digest IS NULL OR content_digest ~ '^[0-9a-f]{64}$')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_text_version_revision_published_at",
                schema: "public",
                table: "text_version_revision",
                sql: "(status = 'published') = (published_at IS NOT NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_text_version_revision_status",
                schema: "public",
                table: "text_version_revision",
                sql: "status IN ('importing', 'validated', 'published')");
        }
    }
}
