using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecurityHub.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPoamEntries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PoamEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    RiskId = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Sequence = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Owner = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ResourcesRequired = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ScheduledCompletionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ExceptionApprovedBy = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ExceptionRationale = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    LastUpdatedUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ClosedUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoamEntries", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PoamEntries_CompanyProfileId_RiskId",
                table: "PoamEntries",
                columns: new[] { "CompanyProfileId", "RiskId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PoamEntries");
        }
    }
}
