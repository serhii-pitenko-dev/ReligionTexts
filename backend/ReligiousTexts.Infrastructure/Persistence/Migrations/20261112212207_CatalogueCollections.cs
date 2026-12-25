using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ReligiousTexts.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CatalogueCollections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "collection",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "text", nullable: false),
                    contents = table.Column<string>(type: "text", nullable: false),
                    decision_reference = table.Column<string>(type: "text", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_collection", x => x.id);
                    table.CheckConstraint("ck_collection_contents", "contents IN ('partial_selection', 'complete')");
                });

            migrationBuilder.CreateTable(
                name: "collection_member",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    collection_id = table.Column<Guid>(type: "uuid", nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false),
                    work_id = table.Column<Guid>(type: "uuid", nullable: true),
                    child_collection_id = table.Column<Guid>(type: "uuid", nullable: true),
                    label = table.Column<string>(type: "text", nullable: true),
                    origin = table.Column<string>(type: "text", nullable: false),
                    decision_reference = table.Column<string>(type: "text", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_collection_member", x => x.id);
                    table.CheckConstraint("ck_collection_member_not_self", "child_collection_id IS DISTINCT FROM collection_id");
                    table.CheckConstraint("ck_collection_member_one_target", "num_nonnulls(work_id, child_collection_id) = 1");
                    table.CheckConstraint("ck_collection_member_origin", "origin IN ('editorial')");
                    table.CheckConstraint("ck_collection_member_position", "position >= 1");
                    table.ForeignKey(
                        name: "fk_collection_member_collection_child_collection_id",
                        column: x => x.child_collection_id,
                        principalSchema: "public",
                        principalTable: "collection",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_collection_member_collection_collection_id",
                        column: x => x.collection_id,
                        principalSchema: "public",
                        principalTable: "collection",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_collection_member_works_work_id",
                        column: x => x.work_id,
                        principalSchema: "public",
                        principalTable: "work",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "collection_name",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    language = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    value = table.Column<string>(type: "text", nullable: false),
                    origin = table.Column<string>(type: "text", nullable: false),
                    collection_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_collection_name", x => x.id);
                    table.CheckConstraint("ck_collection_name_origin", "origin IN ('source_provided', 'editorial')");
                    table.ForeignKey(
                        name: "fk_collection_name_collection_collection_id",
                        column: x => x.collection_id,
                        principalSchema: "public",
                        principalTable: "collection",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_collection_key",
                schema: "public",
                table: "collection",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_collection_member_child_collection_id",
                schema: "public",
                table: "collection_member",
                column: "child_collection_id",
                unique: true,
                filter: "child_collection_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_collection_member_collection_id_position",
                schema: "public",
                table: "collection_member",
                columns: new[] { "collection_id", "position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_collection_member_collection_id_work_id",
                schema: "public",
                table: "collection_member",
                columns: new[] { "collection_id", "work_id" },
                unique: true,
                filter: "work_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_collection_member_work_id",
                schema: "public",
                table: "collection_member",
                column: "work_id");

            migrationBuilder.CreateIndex(
                name: "ix_collection_name_collection_id_language",
                schema: "public",
                table: "collection_name",
                columns: new[] { "collection_id", "language" },
                unique: true);

            // The collection tree has no cycle (M07-B). The unique child index already gives every collection at most one
            // parent and the check forbids self-membership; this trigger refuses a membership that would make a collection
            // a member of its own descendant. It walks up from the new parent through the recorded parents; UNION stops on
            // any repeated row. An AFTER ROW trigger runs once the whole statement is applied, so it also sees the other rows
            // of a multi-row insert. The curation command checks the same rule over the whole file first.
            migrationBuilder.Sql("""
                CREATE FUNCTION public.collection_member_no_cycle() RETURNS trigger
                LANGUAGE plpgsql AS $$
                BEGIN
                    IF NEW.child_collection_id IS NOT NULL AND EXISTS (
                        WITH RECURSIVE ancestors(id) AS (
                            SELECT NEW.collection_id
                            UNION
                            SELECT m.collection_id
                              FROM public.collection_member m
                              JOIN ancestors a ON m.child_collection_id = a.id)
                        SELECT 1 FROM ancestors WHERE id = NEW.child_collection_id)
                    THEN
                        RAISE EXCEPTION 'collection_member %: collection % would contain itself through its members.',
                            NEW.id, NEW.child_collection_id
                            USING ERRCODE = 'check_violation';
                    END IF;

                    RETURN NULL;
                END;
                $$;

                CREATE TRIGGER trg_collection_member_no_cycle
                    AFTER INSERT OR UPDATE OF collection_id, child_collection_id ON public.collection_member
                    FOR EACH ROW EXECUTE FUNCTION public.collection_member_no_cycle();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP TRIGGER trg_collection_member_no_cycle ON public.collection_member;
                DROP FUNCTION public.collection_member_no_cycle();
                """);

            migrationBuilder.DropTable(
                name: "collection_member",
                schema: "public");

            migrationBuilder.DropTable(
                name: "collection_name",
                schema: "public");

            migrationBuilder.DropTable(
                name: "collection",
                schema: "public");
        }
    }
}
