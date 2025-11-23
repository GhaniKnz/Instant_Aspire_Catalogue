using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aspire.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ClearSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM [T_Games];");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // rien à faire ici, on ne remet pas les seeds
        }
    }
}
