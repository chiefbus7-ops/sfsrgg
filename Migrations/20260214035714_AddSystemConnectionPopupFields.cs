using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class AddSystemConnectionPopupFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "amount_account_id",
                table: "services");

            migrationBuilder.DropColumn(
                name: "amount_link",
                table: "services");

            migrationBuilder.DropColumn(
                name: "commission_account_id",
                table: "services");

            migrationBuilder.DropColumn(
                name: "currency_id",
                table: "services");

            migrationBuilder.DropColumn(
                name: "detail",
                table: "services");

            migrationBuilder.DropColumn(
                name: "employee_price",
                table: "services");

            migrationBuilder.DropColumn(
                name: "extra_amount",
                table: "services");

            migrationBuilder.DropColumn(
                name: "extra_programming",
                table: "services");

            migrationBuilder.DropColumn(
                name: "extra_slices",
                table: "services");

            migrationBuilder.DropColumn(
                name: "icon",
                table: "services");

            migrationBuilder.DropColumn(
                name: "icon_backcolor",
                table: "services");

            migrationBuilder.DropColumn(
                name: "icon_color",
                table: "services");

            migrationBuilder.DropColumn(
                name: "image_path",
                table: "services");

            migrationBuilder.DropColumn(
                name: "link_id",
                table: "services");

            migrationBuilder.DropColumn(
                name: "network_id",
                table: "services");

            migrationBuilder.DropColumn(
                name: "price",
                table: "services");

            migrationBuilder.DropColumn(
                name: "price_dollar",
                table: "services");

            migrationBuilder.DropColumn(
                name: "price_saudi",
                table: "services");

            migrationBuilder.DropColumn(
                name: "selected_fields",
                table: "services");

            migrationBuilder.DropColumn(
                name: "submit_button_label",
                table: "services");

            migrationBuilder.DropColumn(
                name: "text_backcolor",
                table: "services");

            migrationBuilder.DropColumn(
                name: "text_color",
                table: "services");

            migrationBuilder.DropColumn(
                name: "type_display",
                table: "services");

            migrationBuilder.DropColumn(
                name: "uniqcode",
                table: "services");

            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'account_no') THEN
                        ALTER TABLE system_connections ADD COLUMN account_no VARCHAR(100);
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'accounting_source') THEN
                        ALTER TABLE system_connections ADD COLUMN accounting_source TEXT;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'alert_customer_accounts') THEN
                        ALTER TABLE system_connections ADD COLUMN alert_customer_accounts TEXT;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'alert_mobile') THEN
                        ALTER TABLE system_connections ADD COLUMN alert_mobile VARCHAR(50);
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'api_no') THEN
                        ALTER TABLE system_connections ADD COLUMN api_no VARCHAR(100);
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'employee_id') THEN
                        ALTER TABLE system_connections ADD COLUMN employee_id INTEGER;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'landline_prefixes') THEN
                        ALTER TABLE system_connections ADD COLUMN landline_prefixes TEXT;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'link_side') THEN
                        ALTER TABLE system_connections ADD COLUMN link_side TEXT;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'max_pay_all_networks') THEN
                        ALTER TABLE system_connections ADD COLUMN max_pay_all_networks NUMERIC;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'min_pay_all_networks') THEN
                        ALTER TABLE system_connections ADD COLUMN min_pay_all_networks NUMERIC;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'password') THEN
                        ALTER TABLE system_connections ADD COLUMN password TEXT;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'status') THEN
                        ALTER TABLE system_connections ADD COLUMN status INTEGER NOT NULL DEFAULT 0;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'stop_if_over_balance') THEN
                        ALTER TABLE system_connections ADD COLUMN stop_if_over_balance INTEGER NOT NULL DEFAULT 0;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'token') THEN
                        ALTER TABLE system_connections ADD COLUMN token TEXT;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'url') THEN
                        ALTER TABLE system_connections ADD COLUMN url VARCHAR(255);
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'username') THEN
                        ALTER TABLE system_connections ADD COLUMN username VARCHAR(150);
                    END IF;
                END $$;
            ");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "services",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)),
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "services",
                type: "character varying(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "services",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'services' AND column_name = 'is_active') THEN
                        ALTER TABLE services ADD COLUMN is_active boolean NOT NULL DEFAULT FALSE;
                    END IF;
                END $$;
            ");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "basic_settings",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)),
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "manual_services_numbers",
                table: "basic_settings",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "default_currency",
                table: "basic_settings",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.Sql(@"
                CREATE TABLE IF NOT EXISTS games (
                    id BIGINT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                    name CHARACTER VARYING(200) NOT NULL,
                    is_active BOOLEAN NOT NULL
                );
            ");

            migrationBuilder.Sql(@"
                CREATE TABLE IF NOT EXISTS service_categories (
                    id BIGINT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                    name CHARACTER VARYING(200) NOT NULL,
                    network CHARACTER VARYING(100) NOT NULL,
                    display_type CHARACTER VARYING(20) NOT NULL,
                    image_path TEXT NULL,
                    icon_class CHARACTER VARYING(120) NULL,
                    icon_color CHARACTER VARYING(20) NULL,
                    icon_bg_color CHARACTER VARYING(20) NULL,
                    text_color CHARACTER VARYING(20) NULL,
                    text_bg_color CHARACTER VARYING(20) NULL,
                    game_notes TEXT NULL,
                    is_active BOOLEAN NOT NULL,
                    sort_order INTEGER NOT NULL,
                    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
                    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
                );
            ");

            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'system_connection_networks') THEN
                        CREATE TABLE system_connection_networks (
                            Id INTEGER GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                            SystemConnectionId INTEGER NOT NULL,
                            Name CHARACTER VARYING(250) NOT NULL,
                            CONSTRAINT FK_system_connection_networks_system_connections_SystemConnectionId
                                FOREIGN KEY (SystemConnectionId) REFERENCES system_connections(id) ON DELETE CASCADE
                        );
                    END IF;
                END $$;
            ");

            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'service_category_games') THEN
                        CREATE TABLE service_category_games (
                            category_id BIGINT NOT NULL,
                            game_id BIGINT NOT NULL,
                            PRIMARY KEY (category_id, game_id),
                            CONSTRAINT FK_service_category_games_games_game_id
                                FOREIGN KEY (game_id) REFERENCES games(id) ON DELETE RESTRICT,
                            CONSTRAINT FK_service_category_games_service_categories_category_id
                                FOREIGN KEY (category_id) REFERENCES service_categories(id) ON DELETE CASCADE
                        );
                    END IF;
                END $$;
            ");

            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'service_category_services') THEN
                        CREATE TABLE service_category_services (
                            category_id BIGINT NOT NULL,
                            service_id BIGINT NOT NULL,
                            PRIMARY KEY (category_id, service_id),
                            CONSTRAINT FK_service_category_services_service_categories_category_id
                                FOREIGN KEY (category_id) REFERENCES service_categories(id) ON DELETE CASCADE,
                            CONSTRAINT FK_service_category_services_services_service_id
                                FOREIGN KEY (service_id) REFERENCES services(id) ON DELETE RESTRICT
                        );
                    END IF;
                END $$;
            ");

            migrationBuilder.Sql(@"CREATE INDEX IF NOT EXISTS ix_service_categories_name ON service_categories (name);");

            migrationBuilder.Sql(@"CREATE INDEX IF NOT EXISTS ix_service_categories_network ON service_categories (network);");

            migrationBuilder.Sql(@"CREATE INDEX IF NOT EXISTS IX_service_category_games_game_id ON service_category_games (game_id);");

            migrationBuilder.Sql(@"CREATE INDEX IF NOT EXISTS ix_scs_service_id ON service_category_services (service_id);");

            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'system_connection_networks' AND column_name = 'systemconnectionid'
                    ) THEN
                        CREATE INDEX IF NOT EXISTS IX_system_connection_networks_SystemConnectionId 
                        ON system_connection_networks (systemconnectionid);
                    ELSIF EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'system_connection_networks' AND column_name = 'system_connection_id'
                    ) THEN
                        CREATE INDEX IF NOT EXISTS IX_system_connection_networks_SystemConnectionId 
                        ON system_connection_networks (system_connection_id);
                    END IF;
                END $$;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "service_category_games");

            migrationBuilder.DropTable(
                name: "service_category_services");

            migrationBuilder.DropTable(
                name: "system_connection_networks");

            migrationBuilder.DropTable(
                name: "games");

            migrationBuilder.DropTable(
                name: "service_categories");

            migrationBuilder.DropColumn(
                name: "account_no",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "accounting_source",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "alert_customer_accounts",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "alert_mobile",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "api_no",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "cancel_threshold",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "employee_id",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "landline_prefixes",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "link_side",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "max_pay_all_networks",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "min_alert",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "min_pay_all_networks",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "min_stop",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "password",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "pending_threshold",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "query_date",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "queue_no",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "retry_minutes",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "status",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "stop_if_over_balance",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "token",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "url",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "username",
                table: "system_connections");

            migrationBuilder.DropColumn(
                name: "is_active",
                table: "services");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "services",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "services",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<int>(
                name: "id",
                table: "services",
                type: "integer",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<int>(
                name: "amount_account_id",
                table: "services",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "amount_link",
                table: "services",
                type: "numeric(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "commission_account_id",
                table: "services",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "currency_id",
                table: "services",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "detail",
                table: "services",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "employee_price",
                table: "services",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "extra_amount",
                table: "services",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "extra_programming",
                table: "services",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "extra_slices",
                table: "services",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "icon",
                table: "services",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "icon_backcolor",
                table: "services",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "icon_color",
                table: "services",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "image_path",
                table: "services",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "link_id",
                table: "services",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "network_id",
                table: "services",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "price",
                table: "services",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "price_dollar",
                table: "services",
                type: "numeric(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "price_saudi",
                table: "services",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "selected_fields",
                table: "services",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "submit_button_label",
                table: "services",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "text_backcolor",
                table: "services",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "text_color",
                table: "services",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "type_display",
                table: "services",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "uniqcode",
                table: "services",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "basic_settings",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<string>(
                name: "manual_services_numbers",
                table: "basic_settings",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "default_currency",
                table: "basic_settings",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true);
        }
    }
}
