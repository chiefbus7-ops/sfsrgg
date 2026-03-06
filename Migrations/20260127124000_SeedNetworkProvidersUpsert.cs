using Microsoft.EntityFrameworkCore.Migrations;

namespace Inspinia.Migrations
{
    public partial class SeedNetworkProvidersUpsert : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS network_providers (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE,
    display_name VARCHAR(150),
    is_direct BOOLEAN NOT NULL DEFAULT TRUE,
    sort_order INTEGER NOT NULL DEFAULT 0,
    clearing_account_id INTEGER NOT NULL,
    fees_account_id INTEGER NULL,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT fk_network_providers_clearing FOREIGN KEY (clearing_account_id) REFERENCES ""Accounts""(""Id"") ON DELETE RESTRICT,
    CONSTRAINT fk_network_providers_fees FOREIGN KEY (fees_account_id) REFERENCES ""Accounts""(""Id"") ON DELETE RESTRICT
);
");

            migrationBuilder.Sql(@"CREATE UNIQUE INDEX IF NOT EXISTS idx_network_providers_name ON network_providers (name);");

            migrationBuilder.Sql(@"
WITH direct AS (
    SELECT ""Id"" AS id FROM ""Accounts"" WHERE ""AccountNumber"" = '1105-001'
), indirect AS (
    SELECT ""Id"" AS id FROM ""Accounts"" WHERE ""AccountNumber"" = '1105-002'
)
INSERT INTO network_providers (name, display_name, is_direct, sort_order, clearing_account_id, fees_account_id, is_active)
VALUES
    (N'شركة النجم',            N'شركة النجم /مباشر',                 TRUE,  10, (SELECT id FROM direct), NULL, TRUE),
    (N'شبكة الحزمي',           N'شبكة الحزمي /مباشر',                TRUE,  20, (SELECT id FROM direct), NULL, TRUE),
    (N'شبكه يمن اكس برس',      N'شبكه يمن اكس برس /مباشر',           TRUE,  30, (SELECT id FROM direct), NULL, TRUE),
    (N'داديه',                 N'داديه/مباشر',                      TRUE,  40, (SELECT id FROM direct), NULL, TRUE),
    (N'الحوشبي',               N'الحوشبي/مباشر',                    TRUE,  50, (SELECT id FROM direct), NULL, TRUE),
    (N'سويد/مال اكسبرس',       N'سويد/مال اكسبرس/غير مباشر',        FALSE, 60, (SELECT id FROM indirect), NULL, TRUE),
    (N'المحيط/المريسي',        N'المحيط/المريسي/غير مباشر',         FALSE, 70, (SELECT id FROM indirect), NULL, TRUE),
    (N'الياباني',              N'الياباني/غير مباشر',               FALSE, 80, (SELECT id FROM indirect), NULL, TRUE),
    (N'الجزيرة اخوان',         N'الجزيرة اخوان/غير مباشر',          FALSE, 90, (SELECT id FROM indirect), NULL, TRUE),
    (N'الهتار',                N'الهتار/ مباشر',                    TRUE, 100, (SELECT id FROM direct), NULL, TRUE),
    (N'التوكل',                N'التوكل/غير مباشر',                 FALSE,110, (SELECT id FROM indirect), NULL, TRUE),
    (N'عبدالقوي العامري',      N'عبدالقوي العامري/غير مباشر',       FALSE,120, (SELECT id FROM indirect), NULL, TRUE),
    (N'احمد العامري',          N'احمد العامري/مباشر',               TRUE, 130, (SELECT id FROM direct), NULL, TRUE),
    (N'المري',                 N'المري/غير مباشر',                  FALSE,140, (SELECT id FROM indirect), NULL, TRUE),
    (N'المميز',                N'المميز/مباشر',                     TRUE, 150, (SELECT id FROM direct), NULL, TRUE),
    (N'شركة البرق',            N'شركة البرق/مباشر',                 TRUE, 160, (SELECT id FROM direct), NULL, TRUE),
    (N'الصيفي',                N'الصيفي/غير مباشر',                 FALSE,170, (SELECT id FROM indirect), NULL, TRUE),
    (N'الناصر',                N'الناصر/غير مباشر',                 FALSE,180, (SELECT id FROM indirect), NULL, TRUE),
    (N'البسيري',               N'البسيري/غير مباشر',                FALSE,190, (SELECT id FROM indirect), NULL, TRUE),
    (N'الشركه العربيه',         N'الشركه العربيه/غير مباشر',         FALSE,200, (SELECT id FROM indirect), NULL, TRUE),
    (N'الحداد',                N'الحداد/غير مباشر',                 FALSE,210, (SELECT id FROM indirect), NULL, TRUE),
    (N'الاكوع',                N'الاكوع',                           TRUE, 220, (SELECT id FROM direct), NULL, TRUE),
    (N'الامتياز',              N'الامتياز/مباشر',                   TRUE, 230, (SELECT id FROM direct), NULL, TRUE)
ON CONFLICT (name) DO UPDATE SET
    display_name = EXCLUDED.display_name,
    is_direct    = COALESCE(EXCLUDED.is_direct, network_providers.is_direct),
    sort_order   = EXCLUDED.sort_order,
    clearing_account_id = CASE 
        WHEN COALESCE(EXCLUDED.is_direct, network_providers.is_direct) 
             THEN (SELECT id FROM direct) 
        ELSE (SELECT id FROM indirect) 
    END,
    is_active = TRUE;
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP INDEX IF EXISTS idx_network_providers_name;");
        }
    }
}
