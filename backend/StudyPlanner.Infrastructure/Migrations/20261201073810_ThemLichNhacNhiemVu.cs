using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StudyPlanner.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ThemLichNhacNhiemVu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_notifications_TaskId_Type",
                table: "thong_bao");

            migrationBuilder.AddColumn<int>(
                name: "ma_lich_nhac",
                table: "thong_bao",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int[]>(
                name: "moc_nhac_truoc_phut",
                table: "nhiem_vu",
                type: "integer[]",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "lich_nhac",
                columns: table => new
                {
                    ma = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ma_nhiem_vu = table.Column<int>(type: "integer", nullable: false),
                    nhac_truoc_phut = table.Column<int>(type: "integer", nullable: false),
                    thoi_diem_nhac = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ngay_huy = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lich_nhac", x => x.ma);
                    table.CheckConstraint("CK_lich_nhac_nhac_truoc_phut", "nhac_truoc_phut BETWEEN 0 AND 525600");
                    table.ForeignKey(
                        name: "FK_lich_nhac_nhiem_vu_ma_nhiem_vu",
                        column: x => x.ma_nhiem_vu,
                        principalTable: "nhiem_vu",
                        principalColumn: "ma",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_notifications_TaskId_Type",
                table: "thong_bao",
                columns: new[] { "ma_nhiem_vu", "loai" },
                unique: true,
                filter: "ma_lich_nhac IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_thong_bao_ma_lich_nhac",
                table: "thong_bao",
                column: "ma_lich_nhac",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lich_nhac_ma_nhiem_vu_nhac_truoc_phut_thoi_diem_nhac",
                table: "lich_nhac",
                columns: new[] { "ma_nhiem_vu", "nhac_truoc_phut", "thoi_diem_nhac" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_thong_bao_lich_nhac_ma_lich_nhac",
                table: "thong_bao",
                column: "ma_lich_nhac",
                principalTable: "lich_nhac",
                principalColumn: "ma",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM lich_nhac)
                        OR EXISTS (SELECT 1 FROM nhiem_vu WHERE moc_nhac_truoc_phut IS NOT NULL) THEN
                        RAISE EXCEPTION 'Cannot downgrade after custom reminders have been configured. Export and reconcile reminders first.';
                    END IF;
                END $$;
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_thong_bao_lich_nhac_ma_lich_nhac",
                table: "thong_bao");

            migrationBuilder.DropTable(
                name: "lich_nhac");

            migrationBuilder.DropIndex(
                name: "IX_notifications_TaskId_Type",
                table: "thong_bao");

            migrationBuilder.DropIndex(
                name: "IX_thong_bao_ma_lich_nhac",
                table: "thong_bao");

            migrationBuilder.DropColumn(
                name: "ma_lich_nhac",
                table: "thong_bao");

            migrationBuilder.DropColumn(
                name: "moc_nhac_truoc_phut",
                table: "nhiem_vu");

            migrationBuilder.CreateIndex(
                name: "IX_notifications_TaskId_Type",
                table: "thong_bao",
                columns: new[] { "ma_nhiem_vu", "loai" },
                unique: true);
        }
    }
}
