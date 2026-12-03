using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ImplementTransCoreUserRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TokenVersion",
                table: "RefreshTokens",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Existing refresh tokens were not issued with a session version.
            // Require a fresh login rather than treating them as version-zero sessions.
            migrationBuilder.Sql(
                "UPDATE [RefreshTokens] SET [IsRevoked] = 1, " +
                "[RevokedAtUtc] = COALESCE([RevokedAtUtc], SYSUTCDATETIME()) " +
                "WHERE [IsRevoked] = 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TokenVersion",
                table: "RefreshTokens");
        }
    }
}
