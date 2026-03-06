using Microsoft.EntityFrameworkCore.Migrations;

namespace Inspinia.Migrations
{
    public partial class AddPeriodHoursToLeaveRequests : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'leave_requests' AND column_name = 'period_hours'
                    ) THEN
                        ALTER TABLE leave_requests ADD COLUMN period_hours varchar(200);
                    END IF;
                END $$;
            ");
            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'leave_requests' AND column_name = 'total_hours'
                    ) THEN
                        ALTER TABLE leave_requests ADD COLUMN total_hours numeric(18,2);
                    END IF;
                END $$;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'leave_requests' AND column_name = 'period_hours'
                    ) THEN
                        ALTER TABLE leave_requests DROP COLUMN period_hours;
                    END IF;
                END $$;
            ");
            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'leave_requests' AND column_name = 'total_hours'
                    ) THEN
                        ALTER TABLE leave_requests DROP COLUMN total_hours;
                    END IF;
                END $$;
            ");
        }
    }
}
