using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ReligiousTexts.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CatalogueReferenceSchemes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "ak_segment_id_revision_id",
                schema: "public",
                table: "segment",
                columns: new[] { "id", "revision_id" });

            migrationBuilder.CreateTable(
                name: "reference_scheme",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "text", nullable: false),
                    syntax = table.Column<string>(type: "text", nullable: false),
                    decision_reference = table.Column<string>(type: "text", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_reference_scheme", x => x.id);
                    table.CheckConstraint("ck_reference_scheme_syntax", "syntax IN ('book_chapter_verse', 'number')");
                });

            migrationBuilder.CreateTable(
                name: "reference_scheme_level",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    scheme_id = table.Column<Guid>(type: "uuid", nullable: false),
                    depth = table.Column<int>(type: "integer", nullable: false),
                    key = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_reference_scheme_level", x => x.id);
                    table.CheckConstraint("ck_reference_scheme_level_depth", "depth >= 1");
                    table.ForeignKey(
                        name: "fk_reference_scheme_level_reference_scheme_scheme_id",
                        column: x => x.scheme_id,
                        principalSchema: "public",
                        principalTable: "reference_scheme",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "segment_locator_set",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scheme_id = table.Column<Guid>(type: "uuid", nullable: false),
                    method = table.Column<string>(type: "text", nullable: false),
                    method_version = table.Column<int>(type: "integer", nullable: false),
                    locator_count = table.Column<int>(type: "integer", nullable: false),
                    digest = table.Column<string>(type: "text", nullable: false),
                    decision_reference = table.Column<string>(type: "text", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_segment_locator_set", x => x.id);
                    table.UniqueConstraint("ak_segment_locator_set_id_revision_id", x => new { x.id, x.revision_id });
                    table.CheckConstraint("ck_segment_locator_set_digest", "digest ~ '^[0-9a-f]{64}$'");
                    table.CheckConstraint("ck_segment_locator_set_locator_count", "locator_count >= 1");
                    table.CheckConstraint("ck_segment_locator_set_method", "method IN ('usfx_bcv')");
                    table.CheckConstraint("ck_segment_locator_set_method_version", "method_version >= 1");
                    table.ForeignKey(
                        name: "fk_segment_locator_set_reference_scheme_scheme_id",
                        column: x => x.scheme_id,
                        principalSchema: "public",
                        principalTable: "reference_scheme",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_segment_locator_set_text_version_revision_revision_id",
                        column: x => x.revision_id,
                        principalSchema: "public",
                        principalTable: "text_version_revision",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "work_canonical_scheme",
                schema: "public",
                columns: table => new
                {
                    work_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scheme_id = table.Column<Guid>(type: "uuid", nullable: false),
                    locus_prefix = table.Column<string>(type: "text", nullable: true),
                    origin = table.Column<string>(type: "text", nullable: false),
                    decision_reference = table.Column<string>(type: "text", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_work_canonical_scheme", x => x.work_id);
                    table.CheckConstraint("ck_work_canonical_scheme_origin", "origin IN ('editorial')");
                    table.ForeignKey(
                        name: "fk_work_canonical_scheme_reference_scheme_scheme_id",
                        column: x => x.scheme_id,
                        principalSchema: "public",
                        principalTable: "reference_scheme",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_work_canonical_scheme_works_work_id",
                        column: x => x.work_id,
                        principalSchema: "public",
                        principalTable: "work",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "reference_scheme_level_name",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    language = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    value = table.Column<string>(type: "text", nullable: false),
                    origin = table.Column<string>(type: "text", nullable: false),
                    level_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_reference_scheme_level_name", x => x.id);
                    table.CheckConstraint("ck_reference_scheme_level_name_origin", "origin IN ('source_provided', 'editorial')");
                    table.ForeignKey(
                        name: "fk_reference_scheme_level_name_reference_scheme_level_level_id",
                        column: x => x.level_id,
                        principalSchema: "public",
                        principalTable: "reference_scheme_level",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "segment_locator",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    set_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    segment_id = table.Column<long>(type: "bigint", nullable: false),
                    source_label = table.Column<string>(type: "text", nullable: false),
                    locator_verbatim = table.Column<string>(type: "text", nullable: false),
                    locus_path = table.Column<string>(type: "text", nullable: false),
                    sort_key = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_segment_locator", x => x.id);
                    table.CheckConstraint("ck_segment_locator_sort_key", "sort_key >= 1");
                    table.ForeignKey(
                        name: "fk_segment_locator_segment_locator_set_set_id_revision_id",
                        columns: x => new { x.set_id, x.revision_id },
                        principalSchema: "public",
                        principalTable: "segment_locator_set",
                        principalColumns: new[] { "id", "revision_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_segment_locator_segment_segment_id_revision_id",
                        columns: x => new { x.segment_id, x.revision_id },
                        principalSchema: "public",
                        principalTable: "segment",
                        principalColumns: new[] { "id", "revision_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_reference_scheme_key",
                schema: "public",
                table: "reference_scheme",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_reference_scheme_level_scheme_id_depth",
                schema: "public",
                table: "reference_scheme_level",
                columns: new[] { "scheme_id", "depth" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_reference_scheme_level_scheme_id_key",
                schema: "public",
                table: "reference_scheme_level",
                columns: new[] { "scheme_id", "key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_reference_scheme_level_name_level_id_language",
                schema: "public",
                table: "reference_scheme_level_name",
                columns: new[] { "level_id", "language" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_segment_locator_segment_id_revision_id",
                schema: "public",
                table: "segment_locator",
                columns: new[] { "segment_id", "revision_id" });

            migrationBuilder.CreateIndex(
                name: "ix_segment_locator_set_id_locus_path",
                schema: "public",
                table: "segment_locator",
                columns: new[] { "set_id", "locus_path" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_segment_locator_set_id_revision_id",
                schema: "public",
                table: "segment_locator",
                columns: new[] { "set_id", "revision_id" });

            migrationBuilder.CreateIndex(
                name: "ix_segment_locator_set_id_segment_id",
                schema: "public",
                table: "segment_locator",
                columns: new[] { "set_id", "segment_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_segment_locator_set_id_sort_key",
                schema: "public",
                table: "segment_locator",
                columns: new[] { "set_id", "sort_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_segment_locator_set_revision_id_scheme_id",
                schema: "public",
                table: "segment_locator_set",
                columns: new[] { "revision_id", "scheme_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_segment_locator_set_scheme_id",
                schema: "public",
                table: "segment_locator_set",
                column: "scheme_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_canonical_scheme_scheme_id",
                schema: "public",
                table: "work_canonical_scheme",
                column: "scheme_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "reference_scheme_level_name",
                schema: "public");

            migrationBuilder.DropTable(
                name: "segment_locator",
                schema: "public");

            migrationBuilder.DropTable(
                name: "work_canonical_scheme",
                schema: "public");

            migrationBuilder.DropTable(
                name: "reference_scheme_level",
                schema: "public");

            migrationBuilder.DropTable(
                name: "segment_locator_set",
                schema: "public");

            migrationBuilder.DropTable(
                name: "reference_scheme",
                schema: "public");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_segment_id_revision_id",
                schema: "public",
                table: "segment");
        }
    }
}
