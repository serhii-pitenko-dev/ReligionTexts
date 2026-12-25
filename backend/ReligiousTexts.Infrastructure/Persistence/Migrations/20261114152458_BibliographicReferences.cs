using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ReligiousTexts.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class BibliographicReferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bibliographic_reference",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    title_language = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    container = table.Column<string>(type: "text", nullable: true),
                    volume = table.Column<string>(type: "text", nullable: true),
                    edition = table.Column<string>(type: "text", nullable: true),
                    year = table.Column<string>(type: "text", nullable: true),
                    page_start = table.Column<string>(type: "text", nullable: true),
                    page_end = table.Column<string>(type: "text", nullable: true),
                    doi = table.Column<string>(type: "text", nullable: true),
                    verification_level = table.Column<string>(type: "text", nullable: false),
                    checked_on = table.Column<DateOnly>(type: "date", nullable: false),
                    verification_basis = table.Column<string>(type: "text", nullable: false),
                    decision_reference = table.Column<string>(type: "text", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bibliographic_reference", x => x.id);
                    table.CheckConstraint("ck_bibliographic_reference_doi", "doi IS NULL OR doi ~ '^10\\.[0-9]{4,9}(\\.[0-9]+)*/\\S+$'");
                    table.CheckConstraint("ck_bibliographic_reference_page_end_needs_start", "page_end IS NULL OR page_start IS NOT NULL");
                    table.CheckConstraint("ck_bibliographic_reference_verification_level", "verification_level IN ('verified', 'verified_from_archive', 'reported_not_confirmed')");
                });

            migrationBuilder.CreateTable(
                name: "bibliographic_reference_author",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    position = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    bibliographic_reference_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bibliographic_reference_author", x => x.id);
                    table.CheckConstraint("ck_bibliographic_reference_author_position", "position >= 1");
                    table.ForeignKey(
                        name: "fk_bibliographic_reference_author_bibliographic_reference_bibl",
                        column: x => x.bibliographic_reference_id,
                        principalSchema: "public",
                        principalTable: "bibliographic_reference",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "bibliographic_reference_link",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    position = table.Column<int>(type: "integer", nullable: false),
                    url = table.Column<string>(type: "text", nullable: false),
                    label = table.Column<string>(type: "text", nullable: true),
                    bibliographic_reference_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bibliographic_reference_link", x => x.id);
                    table.CheckConstraint("ck_bibliographic_reference_link_position", "position >= 1");
                    table.ForeignKey(
                        name: "fk_bibliographic_reference_link_bibliographic_reference_biblio",
                        column: x => x.bibliographic_reference_id,
                        principalSchema: "public",
                        principalTable: "bibliographic_reference",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_bibliographic_reference_key",
                schema: "public",
                table: "bibliographic_reference",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_bibliographic_reference_author_bibliographic_reference_id_p",
                schema: "public",
                table: "bibliographic_reference_author",
                columns: new[] { "bibliographic_reference_id", "position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_bibliographic_reference_link_bibliographic_reference_id_pos",
                schema: "public",
                table: "bibliographic_reference_link",
                columns: new[] { "bibliographic_reference_id", "position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_bibliographic_reference_link_bibliographic_reference_id_url",
                schema: "public",
                table: "bibliographic_reference_link",
                columns: new[] { "bibliographic_reference_id", "url" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bibliographic_reference_author",
                schema: "public");

            migrationBuilder.DropTable(
                name: "bibliographic_reference_link",
                schema: "public");

            migrationBuilder.DropTable(
                name: "bibliographic_reference",
                schema: "public");
        }
    }
}
