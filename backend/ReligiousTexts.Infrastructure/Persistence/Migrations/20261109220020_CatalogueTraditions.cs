using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ReligiousTexts.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CatalogueTraditions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tradition",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "text", nullable: false),
                    decision_reference = table.Column<string>(type: "text", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tradition", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tradition_name",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    language = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    value = table.Column<string>(type: "text", nullable: false),
                    origin = table.Column<string>(type: "text", nullable: false),
                    tradition_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tradition_name", x => x.id);
                    table.CheckConstraint("ck_tradition_name_origin", "origin IN ('source_provided', 'editorial')");
                    table.ForeignKey(
                        name: "fk_tradition_name_tradition_tradition_id",
                        column: x => x.tradition_id,
                        principalSchema: "public",
                        principalTable: "tradition",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "work_tradition_association",
                schema: "public",
                columns: table => new
                {
                    work_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tradition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    origin = table.Column<string>(type: "text", nullable: false),
                    decision_reference = table.Column<string>(type: "text", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_work_tradition_association", x => new { x.work_id, x.tradition_id });
                    table.CheckConstraint("ck_work_tradition_association_origin", "origin IN ('editorial')");
                    table.ForeignKey(
                        name: "fk_work_tradition_association_tradition_tradition_id",
                        column: x => x.tradition_id,
                        principalSchema: "public",
                        principalTable: "tradition",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_work_tradition_association_work_work_id",
                        column: x => x.work_id,
                        principalSchema: "public",
                        principalTable: "work",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_tradition_key",
                schema: "public",
                table: "tradition",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_tradition_name_tradition_id_language",
                schema: "public",
                table: "tradition_name",
                columns: new[] { "tradition_id", "language" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_work_tradition_association_tradition_id",
                schema: "public",
                table: "work_tradition_association",
                column: "tradition_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tradition_name",
                schema: "public");

            migrationBuilder.DropTable(
                name: "work_tradition_association",
                schema: "public");

            migrationBuilder.DropTable(
                name: "tradition",
                schema: "public");
        }
    }
}
