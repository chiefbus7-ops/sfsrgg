using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class CreateWarehousesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GiftCardServices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CategoryName = table.Column<string>(type: "text", nullable: true),
                    CategoryPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    CategoryPriceUSD = table.Column<decimal>(type: "numeric", nullable: false),
                    Service = table.Column<string>(type: "text", nullable: true),
                    UnifiedLinkNumber = table.Column<string>(type: "text", nullable: true),
                    LinkNumber = table.Column<string>(type: "text", nullable: true),
                    LinkAmount = table.Column<decimal>(type: "numeric", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiftCardServices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "numbers_cards",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    card_or_number = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    service = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    category = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    price = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    sale_status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    customer = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    added_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    prepared_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    group_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    serial_from = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    serial_to = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_numbers_cards", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "providers_feeding_settings",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    provider_id = table.Column<int>(type: "integer", nullable: false),
                    min_balance = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    feed_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    transfer_company_id = table.Column<int>(type: "integer", nullable: false),
                    sender_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    sender_mobile = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    receiver_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    receiver_mobile = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    transfer_note = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    client_account = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    notify_account_numbers = table.Column<string>(type: "text", nullable: true),
                    notify_receiver_mobile = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    notify_my_mobile = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    provider_approval = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, defaultValue: "بانتظار الموافقة")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_providers_feeding_settings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "providers_incoming_orders",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    provider_id = table.Column<int>(type: "integer", nullable: true),
                    ProviderId1 = table.Column<int>(type: "integer", nullable: true),
                    amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    remittance_company_id = table.Column<int>(type: "integer", nullable: true),
                    RemittanceCompanyId1 = table.Column<int>(type: "integer", nullable: true),
                    sender_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    sender_mobile = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    receiver_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    receiver_mobile = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    remittance_number = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    voucher_number = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    reply = table.Column<string>(type: "text", nullable: true),
                    system_status = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    provider_status = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_providers_incoming_orders", x => x.id);
                    table.ForeignKey(
                        name: "FK_providers_incoming_orders_providers_ProviderId1",
                        column: x => x.ProviderId1,
                        principalTable: "providers",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_providers_incoming_orders_providers_provider_id",
                        column: x => x.provider_id,
                        principalTable: "providers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_providers_incoming_orders_remittance_companies_RemittanceCo~",
                        column: x => x.RemittanceCompanyId1,
                        principalTable: "remittance_companies",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_providers_incoming_orders_remittance_companies_remittance_c~",
                        column: x => x.remittance_company_id,
                        principalTable: "remittance_companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "providers_outgoing_orders",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    provider_id = table.Column<int>(type: "integer", nullable: true),
                    ProviderId1 = table.Column<int>(type: "integer", nullable: true),
                    amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    remittance_company_id = table.Column<int>(type: "integer", nullable: true),
                    RemittanceCompanyId1 = table.Column<int>(type: "integer", nullable: true),
                    sender_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    sender_mobile = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    receiver_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    receiver_mobile = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    remittance_number = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    reply = table.Column<string>(type: "text", nullable: true),
                    system_status = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    provider_status = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_providers_outgoing_orders", x => x.id);
                    table.ForeignKey(
                        name: "FK_providers_outgoing_orders_providers_ProviderId1",
                        column: x => x.ProviderId1,
                        principalTable: "providers",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_providers_outgoing_orders_providers_provider_id",
                        column: x => x.provider_id,
                        principalTable: "providers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_providers_outgoing_orders_remittance_companies_RemittanceCo~",
                        column: x => x.RemittanceCompanyId1,
                        principalTable: "remittance_companies",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_providers_outgoing_orders_remittance_companies_remittance_c~",
                        column: x => x.remittance_company_id,
                        principalTable: "remittance_companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "warehouses",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    account_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    account_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    is_main_direct = table.Column<bool>(type: "boolean", nullable: false),
                    account_source = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_warehouses", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_numbers_cards_category",
                table: "numbers_cards",
                column: "category");

            migrationBuilder.CreateIndex(
                name: "ix_numbers_cards_sale_status",
                table: "numbers_cards",
                column: "sale_status");

            migrationBuilder.CreateIndex(
                name: "ix_numbers_cards_service",
                table: "numbers_cards",
                column: "service");

            migrationBuilder.CreateIndex(
                name: "ix_providers_feeding_settings_provider",
                table: "providers_feeding_settings",
                column: "provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_incoming_orders_provider",
                table: "providers_incoming_orders",
                column: "provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_incoming_orders_remit_no",
                table: "providers_incoming_orders",
                column: "remittance_number");

            migrationBuilder.CreateIndex(
                name: "ix_incoming_orders_voucher_no",
                table: "providers_incoming_orders",
                column: "voucher_number");

            migrationBuilder.CreateIndex(
                name: "IX_providers_incoming_orders_ProviderId1",
                table: "providers_incoming_orders",
                column: "ProviderId1");

            migrationBuilder.CreateIndex(
                name: "IX_providers_incoming_orders_remittance_company_id",
                table: "providers_incoming_orders",
                column: "remittance_company_id");

            migrationBuilder.CreateIndex(
                name: "IX_providers_incoming_orders_RemittanceCompanyId1",
                table: "providers_incoming_orders",
                column: "RemittanceCompanyId1");

            migrationBuilder.CreateIndex(
                name: "ix_outgoing_orders_provider",
                table: "providers_outgoing_orders",
                column: "provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_outgoing_orders_remit_no",
                table: "providers_outgoing_orders",
                column: "remittance_number");

            migrationBuilder.CreateIndex(
                name: "IX_providers_outgoing_orders_ProviderId1",
                table: "providers_outgoing_orders",
                column: "ProviderId1");

            migrationBuilder.CreateIndex(
                name: "IX_providers_outgoing_orders_remittance_company_id",
                table: "providers_outgoing_orders",
                column: "remittance_company_id");

            migrationBuilder.CreateIndex(
                name: "IX_providers_outgoing_orders_RemittanceCompanyId1",
                table: "providers_outgoing_orders",
                column: "RemittanceCompanyId1");

            migrationBuilder.CreateIndex(
                name: "ix_warehouses_account_number",
                table: "warehouses",
                column: "account_number");

            migrationBuilder.CreateIndex(
                name: "ix_warehouses_name",
                table: "warehouses",
                column: "name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GiftCardServices");

            migrationBuilder.DropTable(
                name: "numbers_cards");

            migrationBuilder.DropTable(
                name: "providers_feeding_settings");

            migrationBuilder.DropTable(
                name: "providers_incoming_orders");

            migrationBuilder.DropTable(
                name: "providers_outgoing_orders");

            migrationBuilder.DropTable(
                name: "warehouses");
        }
    }
}
