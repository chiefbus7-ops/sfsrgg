using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inspinia.Migrations
{
    public partial class BasicSettingsManualServicesNotNull : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE basic_settings 
                SET manual_services_numbers = '' 
                WHERE manual_services_numbers IS NULL;
            ");

            migrationBuilder.Sql(@"
                ALTER TABLE basic_settings 
                ALTER COLUMN manual_services_numbers SET DEFAULT '';
            ");

            migrationBuilder.Sql(@"
                ALTER TABLE basic_settings 
                ALTER COLUMN manual_services_numbers SET NOT NULL;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER TABLE basic_settings 
                ALTER COLUMN manual_services_numbers DROP NOT NULL;
            ");
            migrationBuilder.Sql(@"
                ALTER TABLE basic_settings 
                ALTER COLUMN manual_services_numbers DROP DEFAULT;
            ");
        }
    }
}
