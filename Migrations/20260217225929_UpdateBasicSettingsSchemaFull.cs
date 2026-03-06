using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inspinia.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBasicSettingsSchemaFull : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    -- 1) خدمات التحويل والشحن
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='send_transfer_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN send_transfer_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='receive_transfer_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN receive_transfer_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='instant_recharge_yemen_mobile_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN instant_recharge_yemen_mobile_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='instant_recharge_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN instant_recharge_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='you_packages_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN you_packages_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='instant_recharge_wai_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN instant_recharge_wai_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='instant_recharge_sabafon_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN instant_recharge_sabafon_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='instant_recharge_you_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN instant_recharge_you_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='sabafon_packages_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN sabafon_packages_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='sabafon_units_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN sabafon_units_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='wholesale_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN wholesale_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='mobile_balance_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN mobile_balance_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='internet_discounts_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN internet_discounts_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='fixed_discounts_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN fixed_discounts_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='sabafon_wholesale_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN sabafon_wholesale_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='mobile_wholesale_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN mobile_wholesale_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='you_wholesale_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN you_wholesale_service_id INTEGER NULL;
                    END IF;
                    -- manual_services_numbers إلى نص وقابل للإفراغ
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='manual_services_numbers') THEN
                        ALTER TABLE basic_settings ALTER COLUMN manual_services_numbers TYPE text;
                        ALTER TABLE basic_settings ALTER COLUMN manual_services_numbers DROP NOT NULL;
                    ELSE
                        ALTER TABLE basic_settings ADD COLUMN manual_services_numbers text NULL;
                    END IF;

                    -- 2) خدمات إضافية
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='yemen_mobile_packages_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN yemen_mobile_packages_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='fixed_phone_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN fixed_phone_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='landline_internet_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN landline_internet_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='sabafon_south_packages_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN sabafon_south_packages_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='instant_recharge_sabafon_south_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN instant_recharge_sabafon_south_service_id INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='wifi_cards_sales_service_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN wifi_cards_sales_service_id INTEGER NULL;
                    END IF;
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='default_currency') THEN
                        ALTER TABLE basic_settings ALTER COLUMN default_currency TYPE character varying(10);
                    ELSE
                        ALTER TABLE basic_settings ADD COLUMN default_currency character varying(10) NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='default_commission_account_id') THEN
                        ALTER TABLE basic_settings ADD COLUMN default_commission_account_id INTEGER NULL;
                    END IF;

                    -- 3) SMS + الحسابات المالية
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='sms_notification_services') THEN
                        ALTER TABLE basic_settings ADD COLUMN sms_notification_services text NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='transfer_between_accounts_number') THEN
                        ALTER TABLE basic_settings ADD COLUMN transfer_between_accounts_number text NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='commissions_added_by_admin_number') THEN
                        ALTER TABLE basic_settings ADD COLUMN commissions_added_by_admin_number text NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='sms_payment_numbers') THEN
                        ALTER TABLE basic_settings ADD COLUMN sms_payment_numbers text NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='exchange_fund_account_number') THEN
                        ALTER TABLE basic_settings ADD COLUMN exchange_fund_account_number text NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='full_cards_sales_client_account_number') THEN
                        ALTER TABLE basic_settings ADD COLUMN full_cards_sales_client_account_number text NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='design_number') THEN
                        ALTER TABLE basic_settings ADD COLUMN design_number INTEGER NULL;
                    END IF;

                    -- 4) الكريمي / واتساب / التسديد
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='alkareem_direct_account_numbers') THEN
                        ALTER TABLE basic_settings ADD COLUMN alkareem_direct_account_numbers text NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='alkareem_north_account_numbers') THEN
                        ALTER TABLE basic_settings ADD COLUMN alkareem_north_account_numbers text NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='alkareem_south_account_numbers') THEN
                        ALTER TABLE basic_settings ADD COLUMN alkareem_south_account_numbers text NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='whatsapp_numbers') THEN
                        ALTER TABLE basic_settings ADD COLUMN whatsapp_numbers text NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='sms_payment_waiting_minutes') THEN
                        ALTER TABLE basic_settings ADD COLUMN sms_payment_waiting_minutes INTEGER NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='additional_amount_for_sms_payment') THEN
                        ALTER TABLE basic_settings ADD COLUMN additional_amount_for_sms_payment NUMERIC(18,2) NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='provider_amount_type') THEN
                        ALTER TABLE basic_settings ADD COLUMN provider_amount_type text NULL;
                    END IF;

                    -- 5) بيانات إضافية
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='feeder_name') THEN
                        ALTER TABLE basic_settings ADD COLUMN feeder_name text NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='feeder_phone') THEN
                        ALTER TABLE basic_settings ADD COLUMN feeder_phone text NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='chat_image_upload_token') THEN
                        ALTER TABLE basic_settings ADD COLUMN chat_image_upload_token text NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='web_app_url') THEN
                        ALTER TABLE basic_settings ADD COLUMN web_app_url text NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='employee_login_notification_accounts') THEN
                        ALTER TABLE basic_settings ADD COLUMN employee_login_notification_accounts text NULL;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='whatsapp_confirmation_devices') THEN
                        ALTER TABLE basic_settings ADD COLUMN whatsapp_confirmation_devices text NULL;
                    END IF;

                    -- التوقيت: updated_at إلى timestamptz
                    IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='basic_settings' AND column_name='updated_at') THEN
                        ALTER TABLE basic_settings ALTER COLUMN updated_at TYPE timestamptz;
                    ELSE
                        ALTER TABLE basic_settings ADD COLUMN updated_at timestamptz NOT NULL DEFAULT NOW();
                    END IF;
                END $$;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
