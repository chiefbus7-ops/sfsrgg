using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTrustedCustomersToTimestamptz : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE trusted_customers ALTER COLUMN \"RegDate\" TYPE timestamptz USING \"RegDate\" AT TIME ZONE 'UTC';");
            migrationBuilder.Sql("ALTER TABLE trusted_customers ALTER COLUMN \"BirthDate\" TYPE timestamptz USING \"BirthDate\" AT TIME ZONE 'UTC';");
            migrationBuilder.Sql("ALTER TABLE trusted_customers ALTER COLUMN \"CreatedAt\" TYPE timestamptz USING \"CreatedAt\" AT TIME ZONE 'UTC';");
            migrationBuilder.Sql("ALTER TABLE trusted_customers ALTER COLUMN \"CreatedAt\" SET DEFAULT NOW();");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE trusted_customers ALTER COLUMN \"RegDate\" TYPE timestamp USING \"RegDate\" AT TIME ZONE 'UTC';");
            migrationBuilder.Sql("ALTER TABLE trusted_customers ALTER COLUMN \"BirthDate\" TYPE timestamp USING \"BirthDate\" AT TIME ZONE 'UTC';");
            migrationBuilder.Sql("ALTER TABLE trusted_customers ALTER COLUMN \"CreatedAt\" TYPE timestamp USING \"CreatedAt\" AT TIME ZONE 'UTC';");
            migrationBuilder.Sql("ALTER TABLE trusted_customers ALTER COLUMN \"CreatedAt\" SET DEFAULT NOW();");
        }
    }
}
