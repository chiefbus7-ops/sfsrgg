using Glory77.Data;
using Glory77.Models;
using Inspinia.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Npgsql;
using Rotativa.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ===============================
// Services
// ===============================

// MVC
builder.Services.AddControllersWithViews()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

// Disable anti-forgery globally for testing
builder.Services.AddAntiforgery(o => o.SuppressXFrameOptionsHeader = true);

// Authentication (Cookies)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth2/SignIn";
        options.LogoutPath = "/Auth2/Logout";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        var cookieSecurePolicyStr = builder.Configuration.GetSection("Security")["CookieSecurePolicy"];
        options.Cookie.SecurePolicy = Enum.TryParse(cookieSecurePolicyStr, true, out CookieSecurePolicy sp) ? sp : CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = SameSiteMode.Strict;
    });

// Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    var cookieSecurePolicyStr = builder.Configuration.GetSection("Security")["CookieSecurePolicy"];
    options.Cookie.SecurePolicy = Enum.TryParse(cookieSecurePolicyStr, true, out CookieSecurePolicy sp) ? sp : CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Strict;
});

// HttpContext
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();

// PostgreSQL (🔥 فقط)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    // var useInMemory = (Environment.GetEnvironmentVariable("USE_INMEMORY_DB") ?? "false")
    //     .Equals("true", StringComparison.OrdinalIgnoreCase);
    // if (useInMemory)
    // {
    //     options.UseInMemoryDatabase("glory77_dev");
    //     return;
    // }
    var baseConn = builder.Configuration.GetConnectionString("DefaultConnection");
    var envPwd = Environment.GetEnvironmentVariable("PGPASSWORD") ?? Environment.GetEnvironmentVariable("POSTGRES_PASSWORD");
    var envUser = Environment.GetEnvironmentVariable("POSTGRES_USER");
    var envHost = Environment.GetEnvironmentVariable("PGHOST");
    var envPort = Environment.GetEnvironmentVariable("PGPORT");
    var envDb = Environment.GetEnvironmentVariable("PGDATABASE");
    if (!string.IsNullOrEmpty(baseConn))
    {
        var csb = new NpgsqlConnectionStringBuilder(baseConn);
        if (!string.IsNullOrEmpty(envPwd)) csb.Password = envPwd;
        if (!string.IsNullOrEmpty(envUser)) csb.Username = envUser;
        if (!string.IsNullOrEmpty(envHost)) csb.Host = envHost;
        if (!string.IsNullOrEmpty(envPort) && int.TryParse(envPort, out var p)) csb.Port = p;
        if (!string.IsNullOrEmpty(envDb)) csb.Database = envDb;
        var tried = new List<string>();
        csb.Timeout = 3;
        tried.Add(csb.ToString());
        if (csb.Port != 5432)
        {
            var csb2 = new NpgsqlConnectionStringBuilder(csb.ToString()) { Port = 5432, Timeout = 3 };
            tried.Add(csb2.ToString());
        }
        if (csb.Port != 5433)
        {
            var csb3 = new NpgsqlConnectionStringBuilder(csb.ToString()) { Port = 5433, Timeout = 3 };
            tried.Add(csb3.ToString());
        }
        if (!string.Equals(csb.Host, "localhost", StringComparison.OrdinalIgnoreCase))
        {
            var csb4 = new NpgsqlConnectionStringBuilder(csb.ToString()) { Host = "localhost", Timeout = 3 };
            tried.Add(csb4.ToString());
        }
        if (!string.Equals(csb.Host, "127.0.0.1", StringComparison.OrdinalIgnoreCase))
        {
            var csb5 = new NpgsqlConnectionStringBuilder(csb.ToString()) { Host = "127.0.0.1", Timeout = 3 };
            tried.Add(csb5.ToString());
        }
        string resolved = csb.ToString();
        foreach (var c in tried)
        {
            try
            {
                using var test = new NpgsqlConnection(c);
                test.Open();
                resolved = c;
                break;
            }
            catch { }
        }
        baseConn = resolved;
    }
    options.UseNpgsql(baseConn);
    options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
});

// Application Services
builder.Services.AddScoped<Glory77.Services.IUserService, Glory77.Services.UserService>();
builder.Services.AddScoped<AdminPermissionsService>();
builder.Services.AddSingleton<PermissionsService>();
builder.Services.AddSingleton<DatabasePermissionsService>();
builder.Services.AddScoped<Glory77.Services.IVoucherSequenceService, Glory77.Services.VoucherSequenceService>();

// Performance (اختياري ومفيد)
builder.Services.AddResponseCompression();
builder.Services.AddResponseCaching();
builder.Services.AddSignalR();

var app = builder.Build();

// ===============================
// Middleware
// ===============================

app.Use(async (context, next) =>
{
    context.Response.Headers["Content-Security-Policy"] =
        "default-src 'self'; " +
        "script-src 'self' 'unsafe-inline' cdn.jsdelivr.net cdnjs.cloudflare.com blob:; " +
        "worker-src 'self' blob:; " +
        "style-src 'self' 'unsafe-inline' cdn.jsdelivr.net cdnjs.cloudflare.com fonts.googleapis.com; " +
        "font-src 'self' cdn.jsdelivr.net cdnjs.cloudflare.com fonts.gstatic.com; " +
        "img-src 'self' data:; " +
        "connect-src 'self' cdn.jsdelivr.net cdnjs.cloudflare.com ws: wss:";
    await next();
});

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

// Apply Migrations automatically + verify DB connection
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var useInMemoryStartup = (Environment.GetEnvironmentVariable("USE_INMEMORY_DB") ?? "false")
        .Equals("true", StringComparison.OrdinalIgnoreCase);
    if (!useInMemoryStartup)
    {
        try
        {
            if (!db.Database.CanConnectAsync().GetAwaiter().GetResult())
            {
                Console.WriteLine("[Startup] تحذير: لا يمكن الاتصال بقاعدة البيانات. تأكد من تشغيل PostgreSQL (المنفذ 5433 في appsettings).");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Startup] فشل الاتصال بقاعدة البيانات: {ex.Message}");
            Console.WriteLine("تأكد من: 1) تشغيل خدمة PostgreSQL  2) صحة Host/Port في appsettings (مثلاً Port=5433)  3) وجود قاعدة البيانات glory77_dev");
            // لا تُسقط التطبيق بسبب مشاكل الاتصال في الإقلاع
        }
    }
    if (useInMemoryStartup)
    {
        try { db.Database.EnsureCreated(); } catch (Exception ex) { Console.WriteLine($"[Startup] EnsureCreated فشل (InMemory): {ex.Message}"); }
    }
    else
    {
        var hasMigrations = db.Database.GetMigrations().Any();
        if (hasMigrations)
        {
            try { db.Database.Migrate(); } catch (Exception ex) { Console.WriteLine($"[Startup] Migrate فشل: {ex.Message}"); }
        }
        else
        {
            try { db.Database.EnsureCreated(); } catch (Exception ex) { Console.WriteLine($"[Startup] EnsureCreated فشل: {ex.Message}"); }
        }
    }

    // Ensure 'sms_messages' table exists even if database already initialized without migrations
    try
    {
        var sql = @"
            CREATE TABLE IF NOT EXISTS sms_messages (
                id integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                sender varchar(50) NOT NULL,
                message text NOT NULL,
                time varchar(50),
                device_id varchar(100),
                network varchar(100),
                description text,
                created_at timestamptz NOT NULL DEFAULT (NOW()),
                status varchar(50) NOT NULL DEFAULT 'pending'
            );";
        db.Database.ExecuteSqlRaw(sql);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Startup] إنشاء جدول sms_messages فشل: {ex.Message}");
    }

    // Ensure 'GiftCardServices' table exists
    try
    {
        var sql = @"
            CREATE TABLE IF NOT EXISTS ""GiftCardServices"" (
                ""Id"" SERIAL PRIMARY KEY,
                ""CategoryName"" VARCHAR(200) NOT NULL,
                ""CategoryPrice"" NUMERIC(18,2) NOT NULL DEFAULT 0,
                ""CategoryPriceUSD"" NUMERIC(18,2) NOT NULL DEFAULT 0,
                ""Service"" VARCHAR(100) NOT NULL,
                ""UnifiedLinkNumber"" VARCHAR(100),
                ""LinkNumber"" VARCHAR(100) NOT NULL,
                ""LinkAmount"" NUMERIC(18,2),
                ""CreatedAt"" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
                ""UpdatedAt"" TIMESTAMP WITH TIME ZONE
            );
            CREATE INDEX IF NOT EXISTS ""IX_GiftCardServices_CategoryName"" ON ""GiftCardServices"" (""CategoryName"");
            CREATE INDEX IF NOT EXISTS ""IX_GiftCardServices_Service"" ON ""GiftCardServices"" (""Service"");";
        db.Database.ExecuteSqlRaw(sql);
        Console.WriteLine("[Startup] تم إنشاء جدول GiftCardServices بنجاح");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Startup] إنشاء جدول GiftCardServices فشل: {ex.Message}");
    }

    // Ensure 'whatsapp_message_formattings' table exists
    try
    {
        var sqlWa = @"
            CREATE TABLE IF NOT EXISTS whatsapp_message_formattings (
                id integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                message_title varchar(250),
                message_content text NOT NULL,
                message_type varchar(100) NOT NULL,
                create_date timestamptz NOT NULL DEFAULT (NOW()),
                update_date timestamptz NOT NULL DEFAULT (NOW()),
                status integer NOT NULL DEFAULT 1,
                notes varchar(1000)
            );
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND indexname = 'ix_wa_msg_fmt_type'
                ) THEN
                    CREATE INDEX ix_wa_msg_fmt_type ON whatsapp_message_formattings (message_type);
                END IF;
            END $$;";
        db.Database.ExecuteSqlRaw(sqlWa);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Startup] إنشاء جدول whatsapp_message_formattings فشل: {ex.Message}");
    }

    try
    {
        var sql2 = @"
            CREATE TABLE IF NOT EXISTS message_whatsapp_devices (
                id integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                device_number varchar(100) NOT NULL,
                phone_number varchar(50),
                queue_number integer,
                status integer NOT NULL DEFAULT 1,
                created_at timestamptz NOT NULL DEFAULT (NOW()),
                notes text
            );
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND indexname = 'ux_whatsapp_devices_device_number'
                ) THEN
                    CREATE UNIQUE INDEX ux_whatsapp_devices_device_number ON message_whatsapp_devices (device_number);
                END IF;
            END $$;";
        db.Database.ExecuteSqlRaw(sql2);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Startup] إنشاء جدول message_whatsapp_devices فشل: {ex.Message}");
    }
    
    // Ensure 'smart_whatsapp_responses' table exists
    try
    {
        var sqlS = @"
            CREATE TABLE IF NOT EXISTS smart_whatsapp_responses (
                id integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                keyword varchar(250),
                response text NOT NULL,
                category varchar(100),
                create_date timestamptz NOT NULL DEFAULT (NOW()),
                update_date timestamptz NOT NULL DEFAULT (NOW()),
                status integer NOT NULL DEFAULT 1,
                notes varchar(1000)
            );
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND indexname = 'ix_smart_wa_keyword'
                ) THEN
                    CREATE INDEX ix_smart_wa_keyword ON smart_whatsapp_responses (keyword);
                END IF;
            END $$;";
        db.Database.ExecuteSqlRaw(sqlS);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Startup] إنشاء جدول smart_whatsapp_responses فشل: {ex.Message}");
    }

    // Ensure 'game_card_services' table exists to avoid migration-order conflicts
    try
    {
        var sqlGcs = @"
            CREATE TABLE IF NOT EXISTS game_card_services (
                id integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                service_name varchar(200) NOT NULL,
                link_service varchar(100) NOT NULL,
                send_sms boolean NOT NULL DEFAULT FALSE,
                sms_template varchar(1000),
                fields varchar(500),
                created_at timestamptz NOT NULL DEFAULT (NOW()),
                updated_at timestamptz
            );
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND indexname = 'ix_game_card_services_name'
                ) THEN
                    CREATE INDEX ix_game_card_services_name ON game_card_services (service_name);
                END IF;
                IF NOT EXISTS (
                    SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND indexname = 'ix_game_card_services_link'
                ) THEN
                    CREATE INDEX ix_game_card_services_link ON game_card_services (link_service);
                END IF;
            END $$;";
        db.Database.ExecuteSqlRaw(sqlGcs);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Startup] إنشاء جدول game_card_services فشل: {ex.Message}");
    }

    try
    {
        var sqlNc = @"
            CREATE TABLE IF NOT EXISTS numbers_cards (
                id integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                card_or_number varchar(500) NOT NULL,
                service varchar(200) NOT NULL,
                category varchar(200) NOT NULL,
                price numeric(18,2),
                sale_status varchar(50),
                customer varchar(200),
                added_at timestamptz,
                prepared_at timestamptz,
                group_id varchar(100),
                serial_from varchar(200),
                serial_to varchar(200),
                created_at timestamptz NOT NULL DEFAULT (NOW()),
                updated_at timestamptz
            );
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND indexname = 'ix_numbers_cards_service'
                ) THEN
                    CREATE INDEX ix_numbers_cards_service ON numbers_cards (service);
                END IF;
                IF NOT EXISTS (
                    SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND indexname = 'ix_numbers_cards_category'
                ) THEN
                    CREATE INDEX ix_numbers_cards_category ON numbers_cards (category);
                END IF;
                IF NOT EXISTS (
                    SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND indexname = 'ix_numbers_cards_sale_status'
                ) THEN
                    CREATE INDEX ix_numbers_cards_sale_status ON numbers_cards (sale_status);
                END IF;
            END $$;";
        db.Database.ExecuteSqlRaw(sqlNc);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Startup] إنشاء جدول numbers_cards فشل: {ex.Message}");
    }

    try
    {
        var sqlIn = @"
            CREATE TABLE IF NOT EXISTS providers_incoming_orders (
                id bigserial PRIMARY KEY,
                number varchar(100),
                provider_id integer,
                amount numeric(18,2) NOT NULL DEFAULT 0,
                remittance_company_id integer,
                sender_name varchar(200),
                sender_mobile varchar(50),
                receiver_name varchar(200),
                receiver_mobile varchar(50),
                note varchar(1000),
                remittance_number varchar(200),
                voucher_number varchar(200),
                created_at timestamptz NOT NULL DEFAULT NOW(),
                reply text,
                system_status varchar(100),
                provider_status varchar(100),
                updated_at timestamptz
            );
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND indexname = 'ix_incoming_orders_provider'
                ) THEN
                    CREATE INDEX ix_incoming_orders_provider ON providers_incoming_orders (provider_id);
                END IF;
                IF NOT EXISTS (
                    SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND indexname = 'ix_incoming_orders_remit_no'
                ) THEN
                    CREATE INDEX ix_incoming_orders_remit_no ON providers_incoming_orders (remittance_number);
                END IF;
                IF NOT EXISTS (
                    SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND indexname = 'ix_incoming_orders_voucher_no'
                ) THEN
                    CREATE INDEX ix_incoming_orders_voucher_no ON providers_incoming_orders (voucher_number);
                END IF;
            END $$;";
        db.Database.ExecuteSqlRaw(sqlIn);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Startup] إنشاء جدول providers_incoming_orders فشل: {ex.Message}");
    }

    try
    {
        var sqlOut = @"
            CREATE TABLE IF NOT EXISTS providers_outgoing_orders (
                id bigserial PRIMARY KEY,
                number varchar(100),
                provider_id integer,
                amount numeric(18,2) NOT NULL DEFAULT 0,
                remittance_company_id integer,
                sender_name varchar(200),
                sender_mobile varchar(50),
                receiver_name varchar(200),
                receiver_mobile varchar(50),
                note varchar(1000),
                remittance_number varchar(200),
                created_at timestamptz NOT NULL DEFAULT NOW(),
                reply text,
                system_status varchar(100),
                provider_status varchar(100),
                updated_at timestamptz
            );
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND indexname = 'ix_outgoing_orders_provider'
                ) THEN
                    CREATE INDEX ix_outgoing_orders_provider ON providers_outgoing_orders (provider_id);
                END IF;
                IF NOT EXISTS (
                    SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND indexname = 'ix_outgoing_orders_remit_no'
                ) THEN
                    CREATE INDEX ix_outgoing_orders_remit_no ON providers_outgoing_orders (remittance_number);
                END IF;
            END $$;";
        db.Database.ExecuteSqlRaw(sqlOut);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Startup] إنشاء جدول providers_outgoing_orders فشل: {ex.Message}");
    }

    // Ensure 'providers_feeding_settings' table exists
    try
    {
        var sqlPfs = @"
            CREATE TABLE IF NOT EXISTS providers_feeding_settings (
                id integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                provider_id integer NOT NULL,
                min_balance numeric(18,2) NOT NULL,
                feed_amount numeric(18,2) NOT NULL,
                transfer_company_id integer NOT NULL,
                sender_name varchar(200) NOT NULL,
                sender_mobile varchar(50),
                receiver_name varchar(200) NOT NULL,
                receiver_mobile varchar(50),
                transfer_note varchar(500),
                client_account varchar(200),
                notify_account_numbers text,
                notify_receiver_mobile varchar(50),
                notify_my_mobile varchar(50),
                created_at timestamptz NOT NULL DEFAULT NOW(),
                provider_approval varchar(100) NOT NULL DEFAULT 'بانتظار الموافقة'
            );
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND indexname = 'ix_providers_feeding_settings_provider'
                ) THEN
                    CREATE INDEX ix_providers_feeding_settings_provider ON providers_feeding_settings (provider_id);
                END IF;
            END $$;";
        db.Database.ExecuteSqlRaw(sqlPfs);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Startup] إنشاء جدول providers_feeding_settings فشل: {ex.Message}");
    }

    // Ensure 'whatsapp_marketing_campaigns' table exists
    try
    {
        var sqlMkt = @"
            CREATE TABLE IF NOT EXISTS whatsapp_marketing_campaigns (
                id integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                campaign_name varchar(250) NOT NULL,
                message text NOT NULL,
                target_group varchar(100),
                whatsapp varchar(50),
                schedule_date timestamptz,
                status integer NOT NULL DEFAULT 1,
                notes varchar(1000),
                created_at timestamptz NOT NULL DEFAULT (NOW()),
                updated_at timestamptz NOT NULL DEFAULT (NOW())
            );
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND indexname = 'ix_wa_marketing_campaign_name'
                ) THEN
                    CREATE INDEX ix_wa_marketing_campaign_name ON whatsapp_marketing_campaigns (campaign_name);
                END IF;
            END $$;";
        db.Database.ExecuteSqlRaw(sqlMkt);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Startup] إنشاء جدول whatsapp_marketing_campaigns فشل: {ex.Message}");
    }

    var seedAdmin = (Environment.GetEnvironmentVariable("SEED_DEFAULT_ADMIN") ?? "false")
        .Equals("true", StringComparison.OrdinalIgnoreCase);
    if (seedAdmin)
    {
        var userService = scope.ServiceProvider.GetRequiredService<Glory77.Services.IUserService>();
        var existingAdmin = userService.GetUserByEmailAsync("admin@glory77.com").GetAwaiter().GetResult();
        if (existingAdmin == null)
        {
            var newUser = new Glory77.Models.User
            {
                FullName = "System Administrator",
                Email = "admin@glory77.com",
                Role = Glory77.Models.UserRole.مدير,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                IsEmailVerified = true,
                IsPhoneVerified = true
            };
            userService.CreateUserAsync(newUser, "Admin@2024!").GetAwaiter().GetResult();
        }
    }
 
    // Ensure permissions tables exist if not managed by EF
    // Managed by EF Core migrations

    // Ensure whatsapp_message_formattings table exists
    try
    {
        db.Database.ExecuteSqlRaw(@"
            CREATE TABLE IF NOT EXISTS whatsapp_message_formattings (
                id integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                message_title varchar(250),
                message_content text NOT NULL,
                message_type varchar(100) NOT NULL,
                create_date timestamptz NOT NULL DEFAULT (NOW()),
                update_date timestamptz NOT NULL DEFAULT (NOW()),
                status integer NOT NULL DEFAULT 1,
                notes varchar(1000)
            );
        ");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Startup] إنشاء جدول whatsapp_message_formattings فشل: {ex.Message}");
    }

    // Create index for message_type if not exists
    try
    {
        db.Database.ExecuteSqlRaw(@"
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND indexname = 'ix_wa_msg_fmt_type'
                ) THEN
                    CREATE INDEX ix_wa_msg_fmt_type ON whatsapp_message_formattings (message_type);
                END IF;
            END $$;
        ");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Startup] إنشاء فهرس whatsapp_message_formattings فشل: {ex.Message}");
    }

    // Fix: Add sequence column to discount_vouchers if missing
    try
    {
        db.Database.ExecuteSqlRaw(@"
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 
                    FROM information_schema.columns 
                    WHERE table_name = 'discount_vouchers' 
                    AND column_name = 'sequence'
                ) THEN
                    ALTER TABLE discount_vouchers 
                    ADD COLUMN sequence INTEGER NOT NULL DEFAULT 0;
                END IF;
            END $$;
        ");
    }
    catch { } // Ignore if column already exists or other errors
    
    try
    {
        db.Database.ExecuteSqlRaw(@"
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM information_schema.tables 
                    WHERE table_name = 'customer_journals'
                ) THEN
                    CREATE TABLE customer_journals (
                        id SERIAL PRIMARY KEY,
                        customer_id INT NOT NULL,
                        journal_date DATE NOT NULL,
                        credit NUMERIC(18,2) NOT NULL DEFAULT 0,
                        debit NUMERIC(18,2) NOT NULL DEFAULT 0,
                        currency_id INT NOT NULL,
                        source_id INT NOT NULL,
                        note TEXT,
                        created_at TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT NOW()
                    );
                END IF;
            END $$;
        ");
    }
    catch { }
    
    try
    {
        db.Database.ExecuteSqlRaw(@"
            DO $$
            DECLARE direct_id INTEGER;
            DECLARE indirect_id INTEGER;
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM ""Accounts"" WHERE ""AccountNumber"" = '1105-001'
                ) THEN
                    INSERT INTO ""Accounts"" (""AccountNumber"", ""AccountName"", ""Balance"", ""Currency"", ""IsPrimary"", ""CreatedAt"")
                    VALUES ('1105-001', 'حساب وسيط - شبكات مباشرة', 0, 'YER', FALSE, NOW());
                END IF;
                IF NOT EXISTS (
                    SELECT 1 FROM ""Accounts"" WHERE ""AccountNumber"" = '1105-002'
                ) THEN
                    INSERT INTO ""Accounts"" (""AccountNumber"", ""AccountName"", ""Balance"", ""Currency"", ""IsPrimary"", ""CreatedAt"")
                    VALUES ('1105-002', 'حساب وسيط - شبكات غير مباشرة', 0, 'YER', FALSE, NOW());
                END IF;
                
                IF NOT EXISTS (
                    SELECT 1 FROM information_schema.tables 
                    WHERE table_name = 'network_providers'
                ) THEN
                    CREATE TABLE network_providers (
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
                END IF;
                
                IF NOT EXISTS (
                    SELECT 1 
                    FROM pg_indexes 
                    WHERE tablename = 'network_providers' AND indexname = 'idx_network_providers_name'
                ) THEN
                    CREATE UNIQUE INDEX idx_network_providers_name ON network_providers (name);
                END IF;
                
                SELECT ""Id"" INTO direct_id FROM ""Accounts"" WHERE ""AccountNumber"" = '1105-001';
                SELECT ""Id"" INTO indirect_id FROM ""Accounts"" WHERE ""AccountNumber"" = '1105-002';
                
                IF direct_id IS NULL OR indirect_id IS NULL THEN
                    RETURN;
                END IF;
                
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
            END $$;
        ");
    }
    catch { }
    try { db.Database.ExecuteSqlRaw(@"ALTER TABLE customer_journals ALTER COLUMN note TYPE text;"); } catch {}
    try { db.Database.ExecuteSqlRaw(@"ALTER TABLE customer_journals ALTER COLUMN note DROP NOT NULL;"); } catch {}
    try { db.Database.ExecuteSqlRaw(@"ALTER TABLE customer_journals ALTER COLUMN created_at TYPE timestamp without time zone;"); } catch {}
    try { db.Database.ExecuteSqlRaw(@"ALTER TABLE customer_journals ALTER COLUMN created_at SET DEFAULT NOW();"); } catch {}
    try { db.Database.ExecuteSqlRaw(@"ALTER TABLE customer_journals ALTER COLUMN credit TYPE numeric(18,2);"); } catch {}
    try { db.Database.ExecuteSqlRaw(@"ALTER TABLE customer_journals ALTER COLUMN debit TYPE numeric(18,2);"); } catch {}
    try { db.Database.ExecuteSqlRaw(@"ALTER TABLE customer_journals ALTER COLUMN credit SET DEFAULT 0;"); } catch {}
    try { db.Database.ExecuteSqlRaw(@"ALTER TABLE customer_journals ALTER COLUMN debit SET DEFAULT 0;"); } catch {}
    
    try
    {
        db.Database.ExecuteSqlRaw(@"
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM information_schema.table_constraints 
                    WHERE table_name = 'customer_journals' 
                      AND constraint_name = 'fk_customer_journals_customer'
                ) THEN
                    ALTER TABLE customer_journals 
                    ADD CONSTRAINT fk_customer_journals_customer 
                    FOREIGN KEY (customer_id) REFERENCES customers(id) ON DELETE CASCADE;
                END IF;
            END $$;
        ");
    }
    catch { }
    
    try
    {
        db.Database.ExecuteSqlRaw(@"
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM information_schema.tables 
                    WHERE table_name = 'sim_slides'
                ) THEN
                    CREATE TABLE sim_slides (
                        id SERIAL PRIMARY KEY,
                        slide_number VARCHAR(50),
                        balance NUMERIC(18,2),
                        location INTEGER,
                        password VARCHAR(100),
                        network VARCHAR(100),
                        device VARCHAR(200),
                        employee_id INTEGER,
                        employee_name VARCHAR(200),
                        account_number VARCHAR(100),
                        account_name VARCHAR(200),
                        min_amount NUMERIC(18,2),
                        two_factor_seconds INTEGER,
                        balance_query_code VARCHAR(200),
                        min_auto_feed_balance NUMERIC(18,2),
                        is_working BOOLEAN,
                        payment_dial_code VARCHAR(300),
                        contact_type VARCHAR(20),
                        created_at TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT NOW(),
                        updated_at TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT NOW()
                    );
                END IF;
                IF NOT EXISTS (
                    SELECT 1 
                    FROM pg_indexes 
                    WHERE tablename = 'sim_slides' AND indexname = 'idx_sim_slides_number'
                ) THEN
                    CREATE INDEX idx_sim_slides_number ON sim_slides (slide_number);
                END IF;
            END $$;
        ");
    }
    catch { }
    
    try
    {
        db.Database.ExecuteSqlRaw(@"
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM information_schema.table_constraints 
                    WHERE table_name = 'customer_journals' 
                      AND constraint_name = 'fk_customer_journals_currency'
                ) THEN
                    ALTER TABLE customer_journals 
                    ADD CONSTRAINT fk_customer_journals_currency 
                    FOREIGN KEY (currency_id) REFERENCES currencies(id) ON DELETE CASCADE;
                END IF;
            END $$;
        ");
    }
    catch { }
    
    try
    {
        db.Database.ExecuteSqlRaw(@"
            DO $$
            BEGIN
                IF EXISTS (
                    SELECT 1 FROM information_schema.table_constraints 
                    WHERE table_name = 'customer_journals' 
                      AND constraint_name IN ('fk_customer_journals_source', 'fk_customer_journals_source_accounts', 'fk_customer_journals_source_accounts_lc')
                ) THEN
                    BEGIN
                        EXECUTE (
                            SELECT 'ALTER TABLE customer_journals DROP CONSTRAINT ' || quote_ident(tc.constraint_name)
                            FROM information_schema.table_constraints tc
                            WHERE tc.table_name = 'customer_journals'
                              AND tc.constraint_name IN ('fk_customer_journals_source', 'fk_customer_journals_source_accounts', 'fk_customer_journals_source_accounts_lc')
                            LIMIT 1
                        );
                    EXCEPTION WHEN others THEN
                        -- ignore
                    END;
                END IF;
                
                IF NOT EXISTS (
                    SELECT 1 FROM information_schema.table_constraints 
                    WHERE table_name = 'customer_journals' 
                      AND constraint_name = 'fk_customer_journals_source_accounts'
                ) THEN
                    ALTER TABLE customer_journals 
                    ADD CONSTRAINT fk_customer_journals_source_accounts 
                    FOREIGN KEY (source_id) REFERENCES ""Accounts"" (""Id"") ON DELETE RESTRICT;
                END IF;
            END $$;
        ");
    }
    catch { }
    
    try
    {
        db.Database.ExecuteSqlRaw(@"
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM information_schema.table_constraints 
                    WHERE table_name = 'customer_journals' 
                      AND constraint_name = 'chk_credit_or_debit'
                ) THEN
                    ALTER TABLE customer_journals 
                    ADD CONSTRAINT chk_credit_or_debit 
                    CHECK (credit <> 0 OR debit <> 0);
                END IF;
            END $$;
        ");
    }
    catch { }
    
    try
    {
        db.Database.ExecuteSqlRaw(@"
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM information_schema.tables 
                    WHERE table_name = 'accounting_entries'
                ) THEN
                    CREATE TABLE accounting_entries (
                        id SERIAL PRIMARY KEY,
                        number TEXT NOT NULL,
                        date TIMESTAMP WITHOUT TIME ZONE NOT NULL,
                        type TEXT,
                        status TEXT,
                        account TEXT,
                        cost_center TEXT,
                        amount NUMERIC(18,2) DEFAULT 0,
                        reference TEXT,
                        statement TEXT,
                        created_at TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT NOW()
                    );
                END IF;
            END $$;
        ");
        db.Database.ExecuteSqlRaw(@"
            DO $$
            BEGIN
                BEGIN
                    ALTER TABLE accounting_entries 
                        ALTER COLUMN amount TYPE numeric(18,2),
                        ALTER COLUMN created_at TYPE timestamp without time zone;
                EXCEPTION WHEN others THEN
                END;
            END $$;
        ");
        db.Database.ExecuteSqlRaw(@"
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 
                    FROM pg_indexes 
                    WHERE tablename = 'accounting_entries' AND indexname = 'idx_accounting_entries_date'
                ) THEN
                    CREATE INDEX idx_accounting_entries_date ON accounting_entries (date);
                END IF;
                IF NOT EXISTS (
                    SELECT 1 
                    FROM pg_indexes 
                    WHERE tablename = 'accounting_entries' AND indexname = 'idx_accounting_entries_amount'
                ) THEN
                    CREATE INDEX idx_accounting_entries_amount ON accounting_entries (amount);
                END IF;
            END $$;
        ");
        // Ensure optional FX/currency columns exist (align with model and controller)
        db.Database.ExecuteSqlRaw(@"
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM information_schema.columns 
                    WHERE table_name = 'accounting_entries' AND column_name = 'from_currency'
                ) THEN
                    ALTER TABLE accounting_entries ADD COLUMN from_currency TEXT;
                END IF;
                IF NOT EXISTS (
                    SELECT 1 FROM information_schema.columns 
                    WHERE table_name = 'accounting_entries' AND column_name = 'to_currency'
                ) THEN
                    ALTER TABLE accounting_entries ADD COLUMN to_currency TEXT;
                END IF;
                IF NOT EXISTS (
                    SELECT 1 FROM information_schema.columns 
                    WHERE table_name = 'accounting_entries' AND column_name = 'fx_rate'
                ) THEN
                    ALTER TABLE accounting_entries ADD COLUMN fx_rate NUMERIC(18,4);
                END IF;
                IF NOT EXISTS (
                    SELECT 1 FROM information_schema.columns 
                    WHERE table_name = 'accounting_entries' AND column_name = 'fx_equivalent'
                ) THEN
                    ALTER TABLE accounting_entries ADD COLUMN fx_equivalent NUMERIC(18,2);
                END IF;
                IF NOT EXISTS (
                    SELECT 1 FROM information_schema.columns 
                    WHERE table_name = 'accounting_entries' AND column_name = 'amount_in_words'
                ) THEN
                    ALTER TABLE accounting_entries ADD COLUMN amount_in_words TEXT;
                END IF;
            END $$;
        ");
    }
    catch { }
    try
    {
        db.Database.ExecuteSqlRaw(@"
            DO $$
            BEGIN
                IF EXISTS (
                    SELECT 1 FROM information_schema.tables 
                    WHERE table_name = 'basic_settings'
                ) THEN
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'basic_settings' AND column_name = 'id'
                    ) THEN
                        ALTER TABLE basic_settings ADD COLUMN id BIGSERIAL;
                        UPDATE basic_settings 
                        SET id = nextval(pg_get_serial_sequence('basic_settings','id'))
                        WHERE id IS NULL;
                    END IF;
                    IF NOT EXISTS (
                        SELECT 1 
                        FROM pg_constraint 
                        WHERE conrelid = 'basic_settings'::regclass AND contype = 'p'
                    ) THEN
                        ALTER TABLE basic_settings ADD CONSTRAINT pk_basic_settings PRIMARY KEY (id);
                    END IF;
                END IF;
            END $$;
        ");
    }
    catch { }
    
    try
    {
        db.Database.ExecuteSqlRaw(@"
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM information_schema.tables 
                    WHERE table_name = 'backups'
                ) THEN
                    CREATE TABLE backups (
                        ""Id"" SERIAL PRIMARY KEY,
                        ""BackupName"" VARCHAR(500) NOT NULL UNIQUE,
                        ""Description"" TEXT NULL,
                        ""CreateDate"" TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT NOW(),
                        ""UpdateDate"" TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT NOW(),
                        ""Status"" INTEGER NOT NULL DEFAULT 1,
                        ""Notes"" TEXT NULL
                    );
                END IF;
            END $$;
        ");
    }
    catch { }
}

// Ensure Users table has LockScreenPinHash column for lock screen PIN
try
{
    using (var scope2 = app.Services.CreateScope())
    {
        var db2 = scope2.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db2.Database.ExecuteSqlRaw(@"
            DO $$
            BEGIN
                IF EXISTS (
                    SELECT 1 FROM information_schema.tables 
                    WHERE table_name = 'Users'
                ) THEN
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'Users' AND column_name = 'LockScreenPinHash'
                    ) THEN
                        ALTER TABLE ""Users"" ADD COLUMN ""LockScreenPinHash"" VARCHAR(255);
                    END IF;
                ELSIF EXISTS (
                    SELECT 1 FROM information_schema.tables 
                    WHERE table_name = 'users'
                ) THEN
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'users' AND column_name = 'lockscreenpinhash'
                    ) THEN
                        ALTER TABLE users ADD COLUMN lockscreenpinhash VARCHAR(255);
                    END IF;
                END IF;
            END $$;
        ");
    }
}
catch { }

app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Redirect to lock screen when session is locked (allow LockScreen, VerifyLockPin, SignIn only)
app.Use(async (context, next) =>
{
    var path = (context.Request.Path.Value ?? "").TrimStart('/');
    var isLockScreen = path.StartsWith("Auth2/LockScreen", StringComparison.OrdinalIgnoreCase);
    var isVerifyLockPin = path.StartsWith("Auth2/VerifyLockPin", StringComparison.OrdinalIgnoreCase);
    var isSignIn = path.StartsWith("Auth2/SignIn", StringComparison.OrdinalIgnoreCase) || path.Equals("Auth2", StringComparison.OrdinalIgnoreCase);
    var allowed = isLockScreen || isVerifyLockPin || isSignIn;
    if (!allowed && string.Equals(context.Session.GetString("ScreenLocked"), "1", StringComparison.Ordinal))
    {
        var returnUrl = context.Request.Path + context.Request.QueryString;
        context.Response.Redirect("/Auth2/LockScreen?returnUrl=" + Uri.EscapeDataString(returnUrl));
        return;
    }
    await next();
});

app.UseResponseCompression();
app.UseResponseCaching();

// ===============================
// Routes
// ===============================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Landing}/{action=Index}/{id?}");

app.MapControllers();

app.MapControllerRoute(
    name: "archiveusage",
    pattern: "ArchiveUsage",
    defaults: new { controller = "Archives", action = "Index" });

app.MapControllerRoute(
    name: "customerreports",
    pattern: "CustomerReports",
    defaults: new { controller = "CustomerReports", action = "Index" });

app.MapControllerRoute(
    name: "accounttree-add",
    pattern: "AccountTree/AddAccount",
    defaults: new { controller = "AccountTree", action = "AddAccount" });

app.MapControllerRoute(
    name: "test3-post",
    pattern: "Test3/TestPost",
    defaults: new { controller = "Test3", action = "TestPost" });

// Rotativa (wkhtmltopdf) - فعّل فقط إذا كان الملف موجوداً لتجنب التعطّل
try
{
    var wkDir = System.IO.Path.Combine(app.Environment.WebRootPath ?? "wwwroot", "Rotativa");
    var wkExe = System.IO.Path.Combine(wkDir, "wkhtmltopdf.exe");
    if (System.IO.Directory.Exists(wkDir) && System.IO.File.Exists(wkExe))
    {
        app.UseRotativa();
    }
}
catch
{
    // تجاهل الخطأ: سيتم استخدام عرض HTML كبديل للطباعة
}
app.MapControllerRoute(
    name: "auth",
    pattern: "{controller=Auth2}/{action=SignIn}/{id?}");

app.MapHub<Glory77.Hubs.ChatHub>("/chatHub");
app.MapHub<Glory77.Hubs.MonitoringHub>("/monitoringHub");
app.MapHub<Glory77.Hubs.NotificationHub>("/notificationHub");

app.Run();
