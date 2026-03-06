using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class CreateSuppliesDiscountsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sim_slides",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SlideNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Balance = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    Location = table.Column<int>(type: "integer", nullable: true),
                    Password = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Network = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Device = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    EmployeeId = table.Column<int>(type: "integer", nullable: true),
                    EmployeeName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    AccountNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    AccountName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    MinAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    TwoFactorSeconds = table.Column<int>(type: "integer", nullable: true),
                    BalanceQueryCode = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    MinAutoFeedBalance = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    IsWorking = table.Column<bool>(type: "boolean", nullable: true),
                    PaymentDialCode = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    ContactType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sim_slides", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "idx_sim_slides_number",
                table: "sim_slides",
                column: "SlideNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sim_slides");
        }
    }
}
