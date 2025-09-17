using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlgoNest.Migrations.sitemapMigrations
{
    /// <inheritdoc />
    public partial class InitialCreate33 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Language",
                table: "Visits",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserAgent",
                table: "Visits",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "StatisticsViewModels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TotalVisits = table.Column<int>(type: "int", nullable: false),
                    TodayVisits = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatisticsViewModels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "counts",
                columns: table => new
                {
                    CountryCountId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    VisitStatisticsViewModelId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_counts", x => x.CountryCountId);
                    table.ForeignKey(
                        name: "FK_counts_StatisticsViewModels_VisitStatisticsViewModelId",
                        column: x => x.VisitStatisticsViewModelId,
                        principalTable: "StatisticsViewModels",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_counts_VisitStatisticsViewModelId",
                table: "counts",
                column: "VisitStatisticsViewModelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "counts");

            migrationBuilder.DropTable(
                name: "StatisticsViewModels");

            migrationBuilder.DropColumn(
                name: "Language",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "UserAgent",
                table: "Visits");
        }
    }
}
