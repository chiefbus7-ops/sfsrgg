using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployeesIndexesAndSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE INDEX IF NOT EXISTS idx_employees_phone ON employees(phone_number);
CREATE INDEX IF NOT EXISTS idx_employees_username ON employees(username);
CREATE INDEX IF NOT EXISTS idx_employees_active ON employees(is_active);

INSERT INTO employees (full_name, phone_number, account_name, username, password_hash, is_system_user, created_by)
SELECT 'محمد عبدالرحمن يحيى الوشلي', '777866739', 'حساب الإدارة', 'admin', '$2b$12$XXXXXXXXXXXXXXXXXXXXXXXX', TRUE, 'system'
WHERE NOT EXISTS (SELECT 1 FROM employees WHERE username = 'admin');
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DROP INDEX IF EXISTS idx_employees_phone;
DROP INDEX IF EXISTS idx_employees_username;
DROP INDEX IF EXISTS idx_employees_active;
DELETE FROM employees WHERE username = 'admin';
");
        }
    }
}
