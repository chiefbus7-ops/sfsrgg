using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class FixSystemConnectionColumnsConditional : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.tables 
                        WHERE table_schema = 'public' AND table_name = 'system_connection_networks'
                    ) THEN
                        CREATE TABLE system_connection_networks (
                            Id SERIAL PRIMARY KEY,
                            SystemConnectionId INTEGER NOT NULL,
                            Name VARCHAR(250) NOT NULL,
                            CONSTRAINT fk_scn_conn FOREIGN KEY (SystemConnectionId) 
                                REFERENCES system_connections(id) ON DELETE CASCADE
                        );
                        CREATE INDEX IF NOT EXISTS IX_system_connection_networks_SystemConnectionId 
                            ON system_connection_networks(SystemConnectionId);
                    END IF;
                END $$;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'system_connection_networks') THEN
                        DROP TABLE system_connection_networks;
                    END IF;
                END $$;
            ");
            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'account_no') THEN
                        ALTER TABLE system_connections DROP COLUMN account_no;
                    END IF;
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'accounting_source') THEN
                        ALTER TABLE system_connections DROP COLUMN accounting_source;
                    END IF;
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'alert_customer_accounts') THEN
                        ALTER TABLE system_connections DROP COLUMN alert_customer_accounts;
                    END IF;
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'alert_mobile') THEN
                        ALTER TABLE system_connections DROP COLUMN alert_mobile;
                    END IF;
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'api_no') THEN
                        ALTER TABLE system_connections DROP COLUMN api_no;
                    END IF;
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'employee_id') THEN
                        ALTER TABLE system_connections DROP COLUMN employee_id;
                    END IF;
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'landline_prefixes') THEN
                        ALTER TABLE system_connections DROP COLUMN landline_prefixes;
                    END IF;
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'link_side') THEN
                        ALTER TABLE system_connections DROP COLUMN link_side;
                    END IF;
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'max_pay_all_networks') THEN
                        ALTER TABLE system_connections DROP COLUMN max_pay_all_networks;
                    END IF;
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'min_pay_all_networks') THEN
                        ALTER TABLE system_connections DROP COLUMN min_pay_all_networks;
                    END IF;
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'password') THEN
                        ALTER TABLE system_connections DROP COLUMN password;
                    END IF;
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'status') THEN
                        ALTER TABLE system_connections DROP COLUMN status;
                    END IF;
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'stop_if_over_balance') THEN
                        ALTER TABLE system_connections DROP COLUMN stop_if_over_balance;
                    END IF;
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'token') THEN
                        ALTER TABLE system_connections DROP COLUMN token;
                    END IF;
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'url') THEN
                        ALTER TABLE system_connections DROP COLUMN url;
                    END IF;
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'system_connections' AND column_name = 'username') THEN
                        ALTER TABLE system_connections DROP COLUMN username;
                    END IF;
                END $$;
            ");
        }
    }
}
