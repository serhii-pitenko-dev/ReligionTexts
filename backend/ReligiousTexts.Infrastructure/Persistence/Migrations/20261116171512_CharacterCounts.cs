using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReligiousTexts.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CharacterCounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "revision_character_count",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reading_layer = table.Column<string>(type: "text", nullable: false),
                    method = table.Column<string>(type: "text", nullable: false),
                    method_version = table.Column<int>(type: "integer", nullable: false),
                    character_count = table.Column<long>(type: "bigint", nullable: false),
                    segment_count = table.Column<int>(type: "integer", nullable: false),
                    computed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_revision_character_count", x => x.id);
                    table.CheckConstraint("ck_revision_character_count_counts", "character_count >= 0 AND segment_count >= 1");
                    table.CheckConstraint("ck_revision_character_count_layer", "reading_layer ~ '^[a-z][a-z0-9:_-]{0,63}$'");
                    table.CheckConstraint("ck_revision_character_count_method", "method ~ '^[a-z][a-z0-9-]{0,31}$'");
                    table.CheckConstraint("ck_revision_character_count_method_version", "method_version >= 1");
                    table.ForeignKey(
                        name: "fk_revision_character_count_revisions_revision_id",
                        column: x => x.revision_id,
                        principalSchema: "public",
                        principalTable: "text_version_revision",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_revision_character_count_revision_id_reading_layer_method_m",
                schema: "public",
                table: "revision_character_count",
                columns: new[] { "revision_id", "reading_layer", "method", "method_version" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "revision_character_count",
                schema: "public");
        }
    }
}
