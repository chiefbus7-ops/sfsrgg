using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inspinia.Migrations
{
    /// <summary>
    /// يحذف كل بيانات جدول الإعدادات الأساسية (basic_settings) لإعادة ضبطها.
    /// الجدول يبقى كما هو؛ عند فتح صفحة الإعدادات الأساسية سيتم إنشاء صف جديد تلقائياً.
    /// </summary>
    public partial class ResetBasicSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // مسح كل الصفوف من basic_settings وإعادة تعيين العداد (RESTART IDENTITY)
            migrationBuilder.Sql(@"
                TRUNCATE TABLE basic_settings RESTART IDENTITY;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // لا يمكن استرجاع البيانات المحذوفة؛ الترجيع لا يفعل شيئاً
        }
    }
}
