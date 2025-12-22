using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BidSight.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Providers",
                columns: table => new
                {
                    ProviderId = table.Column<string>(type: "text", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    DocumentId = table.Column<string>(type: "text", nullable: false),
                    SimpleBids = table.Column<int>(type: "integer", nullable: false),
                    TechnicalLinkedBids = table.Column<int>(type: "integer", nullable: false),
                    MultipartBids = table.Column<int>(type: "integer", nullable: false),
                    ExclusiveBids = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Providers", x => new { x.ProviderId, x.Date });
                });

            migrationBuilder.CreateTable(
                name: "Resources",
                columns: table => new
                {
                    ResourceId = table.Column<string>(type: "text", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    ProviderId = table.Column<string>(type: "text", nullable: false),
                    Longitude = table.Column<decimal>(type: "numeric", nullable: false),
                    Latitude = table.Column<decimal>(type: "numeric", nullable: false),
                    SimpleBids = table.Column<int>(type: "integer", nullable: false),
                    TechnicalLinkedBids = table.Column<int>(type: "integer", nullable: false),
                    MultipartBids = table.Column<int>(type: "integer", nullable: false),
                    ExclusiveBids = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resources", x => new { x.ResourceId, x.Date });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Providers");

            migrationBuilder.DropTable(
                name: "Resources");
        }
    }
}
