using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class CreateGameCardServicesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "period_hours",
                table: "leave_requests",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "total_hours",
                table: "leave_requests",
                type: "numeric",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "game_card_services",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    service_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    link_service = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    send_sms = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    sms_template = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    fields = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_game_card_services", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "treasury_apps",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    app_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    created_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treasury_apps", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "treasury_commissions",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    app_id = table.Column<int>(type: "integer", nullable: true),
                    app_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    group_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    amount_from = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    amount_to = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    commission_value = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    is_percent = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treasury_commissions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "treasury_settings",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    app_id = table.Column<int>(type: "integer", nullable: true),
                    app_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    group_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    api_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    account_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    username = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    password = table.Column<string>(type: "text", nullable: true),
                    source_account_id = table.Column<int>(type: "integer", nullable: true),
                    SourceAccountId1 = table.Column<int>(type: "integer", nullable: true),
                    employee_id = table.Column<long>(type: "bigint", nullable: true),
                    EmployeeId1 = table.Column<long>(type: "bigint", nullable: true),
                    use_global_linking = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treasury_settings", x => x.id);
                    table.ForeignKey(
                        name: "FK_treasury_settings_Accounts_SourceAccountId1",
                        column: x => x.SourceAccountId1,
                        principalTable: "Accounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_treasury_settings_Accounts_source_account_id",
                        column: x => x.source_account_id,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_treasury_settings_employees_EmployeeId1",
                        column: x => x.EmployeeId1,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_treasury_settings_employees_employee_id",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_game_card_services_link",
                table: "game_card_services",
                column: "link_service");

            migrationBuilder.CreateIndex(
                name: "ix_game_card_services_name",
                table: "game_card_services",
                column: "service_name");

            migrationBuilder.CreateIndex(
                name: "ix_treasury_apps_name",
                table: "treasury_apps",
                column: "app_name");

            migrationBuilder.CreateIndex(
                name: "ix_treasury_commissions_app",
                table: "treasury_commissions",
                column: "app_id");

            migrationBuilder.CreateIndex(
                name: "ix_treasury_commissions_group",
                table: "treasury_commissions",
                column: "group_name");

            migrationBuilder.CreateIndex(
                name: "ix_treasury_settings_app",
                table: "treasury_settings",
                column: "app_id");

            migrationBuilder.CreateIndex(
                name: "IX_treasury_settings_employee_id",
                table: "treasury_settings",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_treasury_settings_EmployeeId1",
                table: "treasury_settings",
                column: "EmployeeId1");

            migrationBuilder.CreateIndex(
                name: "ix_treasury_settings_group",
                table: "treasury_settings",
                column: "group_name");

            migrationBuilder.CreateIndex(
                name: "IX_treasury_settings_source_account_id",
                table: "treasury_settings",
                column: "source_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_treasury_settings_SourceAccountId1",
                table: "treasury_settings",
                column: "SourceAccountId1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "game_card_services");

            migrationBuilder.DropTable(
                name: "treasury_apps");

            migrationBuilder.DropTable(
                name: "treasury_commissions");

            migrationBuilder.DropTable(
                name: "treasury_settings");

            migrationBuilder.DropColumn(
                name: "period_hours",
                table: "leave_requests");

            migrationBuilder.DropColumn(
                name: "total_hours",
                table: "leave_requests");
        }
    }
}
