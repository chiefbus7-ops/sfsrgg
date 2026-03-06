using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Glory77.Data;

#nullable disable

namespace Inspinia.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260214_AddSystemConnectionsExtended")]
    public partial class AddSystemConnectionsExtended : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER TABLE system_connections 
                ADD COLUMN IF NOT EXISTS api_no VARCHAR(50);
                
                ALTER TABLE system_connections 
                ADD COLUMN IF NOT EXISTS username VARCHAR(100);
                
                ALTER TABLE system_connections 
                ADD COLUMN IF NOT EXISTS token VARCHAR(255);
                
                ALTER TABLE system_connections 
                ADD COLUMN IF NOT EXISTS url VARCHAR(255);
                
                ALTER TABLE system_connections 
                ADD COLUMN IF NOT EXISTS account_no VARCHAR(100);
                
                ALTER TABLE system_connections 
                ADD COLUMN IF NOT EXISTS password VARCHAR(255);
                
                ALTER TABLE system_connections 
                ADD COLUMN IF NOT EXISTS employee_id_ref INT;
                
                ALTER TABLE system_connections 
                ADD COLUMN IF NOT EXISTS accounting_source VARCHAR(100);
                
                ALTER TABLE system_connections 
                ADD COLUMN IF NOT EXISTS status_flag INT DEFAULT 1;
                
                ALTER TABLE system_connections 
                ADD COLUMN IF NOT EXISTS link_side VARCHAR(10);
                
                ALTER TABLE system_connections 
                ADD COLUMN IF NOT EXISTS alert_customer_accounts TEXT;
                
                ALTER TABLE system_connections 
                ADD COLUMN IF NOT EXISTS alert_mobile VARCHAR(50);
                
                ALTER TABLE system_connections 
                ADD COLUMN IF NOT EXISTS min_pay_all_networks NUMERIC(18,2);
                
                ALTER TABLE system_connections 
                ADD COLUMN IF NOT EXISTS max_pay_all_networks NUMERIC(18,2);
                
                ALTER TABLE system_connections 
                ADD COLUMN IF NOT EXISTS stop_if_over_balance INT DEFAULT 0;
                
                ALTER TABLE system_connections 
                ADD COLUMN IF NOT EXISTS landline_prefixes TEXT;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER TABLE system_connections 
                DROP COLUMN IF EXISTS api_no;
                ALTER TABLE system_connections 
                DROP COLUMN IF EXISTS username;
                ALTER TABLE system_connections 
                DROP COLUMN IF EXISTS token;
                ALTER TABLE system_connections 
                DROP COLUMN IF EXISTS url;
                ALTER TABLE system_connections 
                DROP COLUMN IF EXISTS account_no;
                ALTER TABLE system_connections 
                DROP COLUMN IF EXISTS password;
                ALTER TABLE system_connections 
                DROP COLUMN IF EXISTS employee_id_ref;
                ALTER TABLE system_connections 
                DROP COLUMN IF EXISTS accounting_source;
                ALTER TABLE system_connections 
                DROP COLUMN IF EXISTS status_flag;
                ALTER TABLE system_connections 
                DROP COLUMN IF EXISTS link_side;
                ALTER TABLE system_connections 
                DROP COLUMN IF EXISTS alert_customer_accounts;
                ALTER TABLE system_connections 
                DROP COLUMN IF EXISTS alert_mobile;
                ALTER TABLE system_connections 
                DROP COLUMN IF EXISTS min_pay_all_networks;
                ALTER TABLE system_connections 
                DROP COLUMN IF EXISTS max_pay_all_networks;
                ALTER TABLE system_connections 
                DROP COLUMN IF EXISTS stop_if_over_balance;
                ALTER TABLE system_connections 
                DROP COLUMN IF EXISTS landline_prefixes;
            ");
        }
    }
}
