using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class CreateModulesPermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name='employee_permissions') THEN
        DROP TABLE employee_permissions;
    END IF;
    IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name='permissions') THEN
        DROP TABLE permissions;
    END IF;
END $$;
");
            migrationBuilder.CreateTable(
                name: "modules",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name_ar = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    order_no = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_modules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "actions",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name_ar = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_actions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "permissions",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    module_id = table.Column<int>(type: "integer", nullable: false),
                    action_id = table.Column<int>(type: "integer", nullable: true),
                    code = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    name_ar = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_permissions", x => x.id);
                    table.ForeignKey(
                        name: "FK_permissions_modules_module_id",
                        column: x => x.module_id,
                        principalTable: "modules",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_permissions_actions_action_id",
                        column: x => x.action_id,
                        principalTable: "actions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Create unique indexes required for ON CONFLICT upserts
            migrationBuilder.CreateIndex(
                name: "IX_modules_key",
                table: "modules",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_actions_code",
                table: "actions",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_permissions_module_id_code",
                table: "permissions",
                columns: new[] { "module_id", "code" },
                unique: true);
            
            migrationBuilder.CreateIndex(
                name: "IX_permissions_module_id",
                table: "permissions",
                column: "module_id");
            
            migrationBuilder.CreateIndex(
                name: "IX_permissions_action_id",
                table: "permissions",
                column: "action_id");
            
            migrationBuilder.CreateTable(
                name: "permission_extras",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    permission_id = table.Column<int>(type: "integer", nullable: false),
                    code = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    name_ar = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_permission_extras", x => x.id);
                    table.ForeignKey(
                        name: "FK_permission_extras_permissions_permission_id",
                        column: x => x.permission_id,
                        principalTable: "permissions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Seed modules and permissions (module-bound)

            migrationBuilder.CreateTable(
                name: "employee_permissions",
                columns: table => new
                {
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    permission_id = table.Column<int>(type: "integer", nullable: false),
                    granted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_employee_permissions", x => new { x.employee_id, x.permission_id });
                    table.ForeignKey(
                        name: "FK_employee_permissions_employees_employee_id",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_employee_permissions_permissions_permission_id",
                        column: x => x.permission_id,
                        principalTable: "permissions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_permissions",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    permission_id = table.Column<int>(type: "integer", nullable: false),
                    granted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_permissions", x => new { x.user_id, x.permission_id });
                    table.ForeignKey(
                        name: "FK_user_permissions_users_user_id",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_permissions_permissions_permission_id",
                        column: x => x.permission_id,
                        principalTable: "permissions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql(@"
INSERT INTO modules (key, name_ar, order_no) VALUES
('clients','العملاء',1),
('employees','الموظفين',2),
('services','الخدمات',3),
('operations','البيانات / العمليات',4),
('insurance','مبالغ التأمين',5),
('sim_packages','باقات الشرائح',6),
('sim_numbers','أرقام الشرائح',7),
('invoices','الفواتير',8),
('client_daily','يوميات العملاء',9),
('employee_daily','يوميات الموظفين',10),
('reports','التقارير',90),
('settings','الإعدادات',100)
ON CONFLICT (key) DO NOTHING;

INSERT INTO actions (code, name_ar) VALUES
('view','مشاهدة'),
('add','إضافة'),
('update','تحديث'),
('delete','حذف'),
('print','طباعة'),
('activate','تفعيل'),
('deactivate','إلغاء التفعيل'),
('import','استيراد'),
('export','تصدير'),
('approve','اعتماد'),
('cancel','الغاء'),
('link','ربط'),
('unlink','الغاء الربط'),
('special','صلاحية خاصة')
ON CONFLICT (code) DO NOTHING;

INSERT INTO permissions (module_id, code, name_ar, sort_order, created_at)
SELECT m.id, v.code, v.name_ar, v.sort_order, NOW()
FROM modules m
CROSS JOIN (VALUES 
('view','مشاهدة',1),
('add','إضافة',2),
('edit','تعديل',3),
('delete','حذف',4),
('print','طباعة',5),
('activate','تفعيل',6),
('deactivate','إلغاء التفعيل',7)
) AS v(code,name_ar,sort_order)
ON CONFLICT (module_id, code) DO NOTHING;
");

            // No module_permissions table in this design

            migrationBuilder.CreateIndex(
                name: "IX_employee_permissions_permission_id",
                table: "employee_permissions",
                column: "permission_id");
            
            migrationBuilder.CreateIndex(
                name: "IX_user_permissions_permission_id",
                table: "user_permissions",
                column: "permission_id");
            
            migrationBuilder.CreateIndex(
                name: "IX_permission_extras_permission_id",
                table: "permission_extras",
                column: "permission_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "employee_permissions");

            migrationBuilder.DropTable(
                name: "modules");

            migrationBuilder.DropTable(
                name: "permissions");
        }
    }
}
