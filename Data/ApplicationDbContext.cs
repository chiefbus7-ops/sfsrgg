using Microsoft.EntityFrameworkCore;
using Glory77.Models;
using Inspinia.Models;

namespace Glory77.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Add your DbSets here
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Provider> Providers { get; set; }
        public DbSet<MatchingReport> MatchingReports { get; set; }
        public DbSet<SystemConnection> SystemConnections { get; set; }
        public DbSet<BasicSetting> BasicSettings { get; set; }
        // Removed PaymentDistributionPrinciples DbSet
        public DbSet<Glory77.Models.EmployeeDevice> EmployeeDevices { get; set; }
        public DbSet<PaymentDistribution> PaymentDistributions { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerUser> CustomerUsers { get; set; }
        public DbSet<CustomerDevice> CustomerDevices { get; set; }
        public DbSet<CustomerIpDomain> CustomerIpDomains { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<LiveOperation> LiveOperations { get; set; }
        public DbSet<FeedingVoucher> FeedingVouchers { get; set; }
        public DbSet<DataItem> DataItems { get; set; }
        public DbSet<AccountingEntry> AccountingEntries { get; set; }
        // New receipt models
        public DbSet<ReceiptSetting> ReceiptSettings { get; set; }
        public DbSet<WarehouseReceipt> WarehouseReceipts { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        // Cash boxes for account tree
        public DbSet<CashBox> CashBoxes { get; set; }
        // Branches model
        public DbSet<Branch> Branches { get; set; }
        
        // Private settings model
        public DbSet<PrivateSetting> PrivateSettings { get; set; }
        
        // Customer Journal model
        public DbSet<CustomerJournal> CustomerJournals { get; set; }
        
        // Account Transfer model
        public DbSet<AccountTransfer> AccountTransfers { get; set; }
        
        // Employee Journal model
        public DbSet<EmployeeJournal> EmployeeJournals { get; set; }
        
        // Insurance Amounts model
        public DbSet<InsuranceAmount> InsuranceAmounts { get; set; }

        // HR Settings model
        public DbSet<HRSetting> HRSettings { get; set; }

        // Leave Requests model
        public DbSet<LeaveRequest> LeaveRequests { get; set; }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<JournalEntry> JournalEntries { get; set; }
        public DbSet<JournalEntryDetail> JournalEntryDetails { get; set; }
        public DbSet<MonthlyTransfer> MonthlyTransfers { get; set; }
        public DbSet<RechargeOperation> RechargeOperations { get; set; }
        public DbSet<DeviceEntity> Devices { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<EmployeePermissionLink> EmployeePermissionLinks { get; set; }
        public DbSet<UserPermissionLink> UserPermissionLinks { get; set; }
        public DbSet<AppAction> Actions { get; set; }
        public DbSet<PermissionExtra> PermissionExtras { get; set; }
        public DbSet<ReservedAccountRule> ReservedAccountRules { get; set; }
        public DbSet<TrustedCustomer> TrustedCustomers { get; set; }
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<ExchangeRate> ExchangeRates { get; set; }
        public DbSet<CurrencyExchange> CurrencyExchanges { get; set; }
        
        // Voucher system models
        public DbSet<Voucher> Vouchers { get; set; }
        public DbSet<VoucherEntry> VoucherEntries { get; set; }
        public DbSet<VoucherSequence> VoucherSequences { get; set; }
        public DbSet<DiscountVoucher> DiscountVouchers { get; set; }
        public DbSet<DiscountVoucherDetail> DiscountVoucherDetails { get; set; }
        public DbSet<JournalSource> JournalSources { get; set; }
        public DbSet<NetworkProvider> NetworkProviders { get; set; }
        public DbSet<YouCategory> YouCategories { get; set; }
        public DbSet<YouPackage> YouPackages { get; set; }
        public DbSet<WifiPackage> WifiPackages { get; set; }
        public DbSet<BaqatWifi> BaqatWifi { get; set; }
        public DbSet<PricingRatioByAmount> PricingRatiosByAmount { get; set; }
        public DbSet<AdditionalCommission> AdditionalCommissions { get; set; }
        public DbSet<YemenForgePackage> YemenForgePackages { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<RemittanceCompany> RemittanceCompanies { get; set; }
        public DbSet<ServiceCategory> ServiceCategories { get; set; }
        public DbSet<ServiceCategoryService> ServiceCategoryServices { get; set; }
        public DbSet<MessageFormatting> MessageFormattings { get; set; }
        public DbSet<WhatsAppMessageFormatting> WhatsAppMessageFormattings { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<ServiceCategoryGame> ServiceCategoryGames { get; set; }
        public DbSet<SystemConnectionNetwork> SystemConnectionNetworks { get; set; }
        public DbSet<WebDevice> WebDevices { get; set; }
        public DbSet<CommissionRatioGroup> CommissionRatioGroups { get; set; }
        public DbSet<ProDistributionPrinciple> ProDistributionPrinciples { get; set; }
        public DbSet<ProDistributionProvider> ProDistributionProviders { get; set; }
        public DbSet<ProDistributionProviderNetwork> ProDistributionProviderNetworks { get; set; }
        public DbSet<Backup> Backups { get; set; }
        public DbSet<SimSlide> SimSlides { get; set; }
        public DbSet<SuppliesDiscount> SuppliesDiscounts { get; set; }
        public DbSet<BlacklistEntry> BlacklistEntries { get; set; }
        public DbSet<SmsMessage> SmsMessages { get; set; }
        public DbSet<MessageWhatsAppDevice> MessageWhatsAppDevices { get; set; }
        public DbSet<SmartWhatsAppResponse> SmartWhatsAppResponses { get; set; }
        public DbSet<WhatsAppMarketingCampaign> WhatsAppMarketingCampaigns { get; set; }
        public DbSet<AttendanceRecord> AttendanceRecords { get; set; }
        public DbSet<TreasuryApp> TreasuryApps { get; set; }
        public DbSet<TreasurySetting> TreasurySettings { get; set; }
        public DbSet<TreasuryCommission> TreasuryCommissions { get; set; }
        public DbSet<GameCardService> GameCardServices { get; set; }
        public DbSet<GiftCardService> GiftCardServices { get; set; }
        public DbSet<NumbersCard> NumbersCards { get; set; }
        public DbSet<ProviderFeedingSetting> ProviderFeedingSettings { get; set; }
        public DbSet<ProviderOutgoingOrder> ProviderOutgoingOrders { get; set; }
        public DbSet<ProviderIncomingOrder> ProviderIncomingOrders { get; set; }
        public DbSet<MerchantCategory> MerchantCategories { get; set; }
        
        public override int SaveChanges()
        {
            var now = System.DateTime.UtcNow;
            foreach (var e in ChangeTracker.Entries<Service>())
            {
                if (e.State == Microsoft.EntityFrameworkCore.EntityState.Added) e.Entity.CreatedAt = now;
                if (e.State == Microsoft.EntityFrameworkCore.EntityState.Added || e.State == Microsoft.EntityFrameworkCore.EntityState.Modified) e.Entity.UpdatedAt = now;
            }
            return base.SaveChanges();
        }
        
        public override System.Threading.Tasks.Task<int> SaveChangesAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            var now = System.DateTime.UtcNow;
            foreach (var e in ChangeTracker.Entries<Service>())
            {
                if (e.State == Microsoft.EntityFrameworkCore.EntityState.Added) e.Entity.CreatedAt = now;
                if (e.State == Microsoft.EntityFrameworkCore.EntityState.Added || e.State == Microsoft.EntityFrameworkCore.EntityState.Modified) e.Entity.UpdatedAt = now;
            }
            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TreasuryApp>(entity =>
            {
                entity.ToTable("treasury_apps");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.AppName).HasMaxLength(200).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
                entity.Property(e => e.CreatedBy).HasMaxLength(100);
                entity.HasIndex(e => e.AppName).HasDatabaseName("ix_treasury_apps_name");
            });
            
            modelBuilder.Entity<TreasurySetting>(entity =>
            {
                entity.ToTable("treasury_settings");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.AppId).HasColumnName("app_id");
                entity.Property(e => e.AppName).HasColumnName("app_name").HasMaxLength(200);
                entity.Property(e => e.GroupName).HasColumnName("group_name").HasMaxLength(200);
                entity.Property(e => e.ApiUrl).HasColumnName("api_url").HasMaxLength(500);
                entity.Property(e => e.AccountNumber).HasColumnName("account_number").HasMaxLength(100);
                entity.Property(e => e.Username).HasColumnName("username").HasMaxLength(150);
                entity.Property(e => e.Password).HasColumnName("password");
                entity.Property(e => e.SourceAccountId).HasColumnName("source_account_id");
                entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
                entity.Property(e => e.UseGlobalLinking).HasColumnName("use_global_linking").HasDefaultValue(false);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                entity.HasIndex(e => e.AppId).HasDatabaseName("ix_treasury_settings_app");
                entity.HasIndex(e => e.GroupName).HasDatabaseName("ix_treasury_settings_group");
                entity.HasOne<Account>()
                      .WithMany()
                      .HasForeignKey(e => e.SourceAccountId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<Employee>()
                      .WithMany()
                      .HasForeignKey(e => e.EmployeeId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
            
            modelBuilder.Entity<TreasuryCommission>(entity =>
            {
                entity.ToTable("treasury_commissions");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.AppId).HasColumnName("app_id");
                entity.Property(e => e.AppName).HasColumnName("app_name").HasMaxLength(200);
                entity.Property(e => e.GroupName).HasColumnName("group_name").HasMaxLength(200);
                entity.Property(e => e.AmountFrom).HasColumnName("amount_from").HasColumnType("decimal(18,2)");
                entity.Property(e => e.AmountTo).HasColumnName("amount_to").HasColumnType("decimal(18,2)");
                entity.Property(e => e.CommissionValue).HasColumnName("commission_value").HasColumnType("decimal(18,4)");
                entity.Property(e => e.IsPercent).HasColumnName("is_percent").HasDefaultValue(false);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                entity.HasIndex(e => e.AppId).HasDatabaseName("ix_treasury_commissions_app");
                entity.HasIndex(e => e.GroupName).HasDatabaseName("ix_treasury_commissions_group");
            });

            modelBuilder.Entity<ProviderFeedingSetting>(entity =>
            {
                entity.ToTable("providers_feeding_settings");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.ProviderId).HasColumnName("provider_id");
                entity.Property(e => e.MinBalance).HasColumnName("min_balance").HasColumnType("numeric(18,2)");
                entity.Property(e => e.FeedAmount).HasColumnName("feed_amount").HasColumnType("numeric(18,2)");
                entity.Property(e => e.TransferCompanyId).HasColumnName("transfer_company_id");
                entity.Property(e => e.SenderName).HasColumnName("sender_name").HasMaxLength(200).IsRequired();
                entity.Property(e => e.SenderMobile).HasColumnName("sender_mobile").HasMaxLength(50);
                entity.Property(e => e.ReceiverName).HasColumnName("receiver_name").HasMaxLength(200).IsRequired();
                entity.Property(e => e.ReceiverMobile).HasColumnName("receiver_mobile").HasMaxLength(50);
                entity.Property(e => e.TransferNote).HasColumnName("transfer_note").HasMaxLength(500);
                entity.Property(e => e.ClientAccount).HasColumnName("client_account").HasMaxLength(200);
                entity.Property(e => e.NotifyAccountNumbers).HasColumnName("notify_account_numbers");
                entity.Property(e => e.NotifyReceiverMobile).HasColumnName("notify_receiver_mobile").HasMaxLength(50);
                entity.Property(e => e.NotifyMyMobile).HasColumnName("notify_my_mobile").HasMaxLength(50);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
                entity.Property(e => e.ProviderApproval).HasColumnName("provider_approval").HasMaxLength(100).HasDefaultValue("بانتظار الموافقة");
                entity.HasIndex(e => e.ProviderId).HasDatabaseName("ix_providers_feeding_settings_provider");
            });

            modelBuilder.Entity<GameCardService>(entity =>
            {
                entity.ToTable("game_card_services");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.ServiceName).HasColumnName("service_name").HasMaxLength(200).IsRequired();
                entity.Property(e => e.LinkService).HasColumnName("link_service").HasMaxLength(100).IsRequired();
                entity.Property(e => e.SendSms).HasColumnName("send_sms").HasDefaultValue(false);
                entity.Property(e => e.SmsTemplate).HasColumnName("sms_template").HasMaxLength(1000);
                entity.Property(e => e.Fields).HasColumnName("fields").HasMaxLength(500);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                entity.HasIndex(e => e.ServiceName).HasDatabaseName("ix_game_card_services_name");
                entity.HasIndex(e => e.LinkService).HasDatabaseName("ix_game_card_services_link");
            });

            modelBuilder.Entity<ProviderOutgoingOrder>(entity =>
            {
                entity.ToTable("providers_outgoing_orders");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.Number).HasColumnName("number").HasMaxLength(100);
                entity.Property(e => e.ProviderId).HasColumnName("provider_id");
                entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("numeric(18,2)");
                entity.Property(e => e.RemittanceCompanyId).HasColumnName("remittance_company_id");
                entity.Property(e => e.SenderName).HasColumnName("sender_name").HasMaxLength(200);
                entity.Property(e => e.SenderMobile).HasColumnName("sender_mobile").HasMaxLength(50);
                entity.Property(e => e.ReceiverName).HasColumnName("receiver_name").HasMaxLength(200);
                entity.Property(e => e.ReceiverMobile).HasColumnName("receiver_mobile").HasMaxLength(50);
                entity.Property(e => e.Note).HasColumnName("note").HasMaxLength(1000);
                entity.Property(e => e.RemittanceNumber).HasColumnName("remittance_number").HasMaxLength(200);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
                entity.Property(e => e.Reply).HasColumnName("reply");
                entity.Property(e => e.SystemStatus).HasColumnName("system_status").HasMaxLength(100);
                entity.Property(e => e.ProviderStatus).HasColumnName("provider_status").HasMaxLength(100);
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                entity.HasIndex(e => e.ProviderId).HasDatabaseName("ix_outgoing_orders_provider");
                entity.HasIndex(e => e.RemittanceNumber).HasDatabaseName("ix_outgoing_orders_remit_no");
                entity.HasOne<Provider>()
                      .WithMany()
                      .HasForeignKey(e => e.ProviderId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<RemittanceCompany>()
                      .WithMany()
                      .HasForeignKey(e => e.RemittanceCompanyId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<NumbersCard>(entity =>
            {
                entity.ToTable("numbers_cards");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.CardOrNumber).HasColumnName("card_or_number").HasMaxLength(500).IsRequired();
                entity.Property(e => e.Service).HasColumnName("service").HasMaxLength(200).IsRequired();
                entity.Property(e => e.Category).HasColumnName("category").HasMaxLength(200).IsRequired();
                entity.Property(e => e.Price).HasColumnName("price").HasColumnType("decimal(18,2)");
                entity.Property(e => e.SaleStatus).HasColumnName("sale_status").HasMaxLength(50);
                entity.Property(e => e.Customer).HasColumnName("customer").HasMaxLength(200);
                entity.Property(e => e.AddedAt).HasColumnName("added_at");
                entity.Property(e => e.PreparedAt).HasColumnName("prepared_at");
                entity.Property(e => e.GroupId).HasColumnName("group_id").HasMaxLength(100);
                entity.Property(e => e.SerialFrom).HasColumnName("serial_from").HasMaxLength(200);
                entity.Property(e => e.SerialTo).HasColumnName("serial_to").HasMaxLength(200);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                entity.HasIndex(e => e.Service).HasDatabaseName("ix_numbers_cards_service");
                entity.HasIndex(e => e.Category).HasDatabaseName("ix_numbers_cards_category");
                entity.HasIndex(e => e.SaleStatus).HasDatabaseName("ix_numbers_cards_sale_status");
            });

            modelBuilder.Entity<ProviderIncomingOrder>(entity =>
            {
                entity.ToTable("providers_incoming_orders");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.Number).HasColumnName("number").HasMaxLength(100);
                entity.Property(e => e.ProviderId).HasColumnName("provider_id");
                entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("numeric(18,2)");
                entity.Property(e => e.RemittanceCompanyId).HasColumnName("remittance_company_id");
                entity.Property(e => e.SenderName).HasColumnName("sender_name").HasMaxLength(200);
                entity.Property(e => e.SenderMobile).HasColumnName("sender_mobile").HasMaxLength(50);
                entity.Property(e => e.ReceiverName).HasColumnName("receiver_name").HasMaxLength(200);
                entity.Property(e => e.ReceiverMobile).HasColumnName("receiver_mobile").HasMaxLength(50);
                entity.Property(e => e.Note).HasColumnName("note").HasMaxLength(1000);
                entity.Property(e => e.RemittanceNumber).HasColumnName("remittance_number").HasMaxLength(200);
                entity.Property(e => e.VoucherNumber).HasColumnName("voucher_number").HasMaxLength(200);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
                entity.Property(e => e.Reply).HasColumnName("reply");
                entity.Property(e => e.SystemStatus).HasColumnName("system_status").HasMaxLength(100);
                entity.Property(e => e.ProviderStatus).HasColumnName("provider_status").HasMaxLength(100);
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                entity.HasIndex(e => e.ProviderId).HasDatabaseName("ix_incoming_orders_provider");
                entity.HasIndex(e => e.RemittanceNumber).HasDatabaseName("ix_incoming_orders_remit_no");
                entity.HasIndex(e => e.VoucherNumber).HasDatabaseName("ix_incoming_orders_voucher_no");
                entity.HasOne<Provider>()
                      .WithMany()
                      .HasForeignKey(e => e.ProviderId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<RemittanceCompany>()
                      .WithMany()
                      .HasForeignKey(e => e.RemittanceCompanyId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<SuppliesDiscount>(entity =>
            {
                entity.ToTable("supplies_discounts");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).UseIdentityByDefaultColumn();
                entity.Property(e => e.Name).HasMaxLength(250).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.DiscountPercentage).HasColumnType("decimal(18,4)").HasDefaultValue(0);
                entity.Property(e => e.FixedDiscount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(e => e.CreateDate).HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdateDate).HasDefaultValueSql("NOW()");
                entity.Property(e => e.Status).HasDefaultValue(1);
                entity.Property(e => e.Notes).HasMaxLength(1000);
                entity.HasIndex(e => e.Name).HasDatabaseName("ix_supplies_discounts_name");
            });

            modelBuilder.Entity<DeviceEntity>(entity =>
            {
                entity.ToTable("devices");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DeviceName).HasMaxLength(200).IsRequired();
                entity.Property(e => e.MobileNumber).HasMaxLength(50);
                entity.Property(e => e.DeviceNumber).HasMaxLength(100).IsRequired();
                entity.Property(e => e.SerialNumber).HasMaxLength(100);
                entity.Property(e => e.DeviceType).HasMaxLength(100);
                entity.Property(e => e.Account).HasMaxLength(150);
                entity.Property(e => e.Network).HasMaxLength(100);
                entity.Property(e => e.SimCode).HasMaxLength(100);
                entity.Property(e => e.Coverage).HasMaxLength(200);
                entity.Property(e => e.Notes).HasMaxLength(1000);
                entity.Property(e => e.MinAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Balance).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Status).HasDefaultValue(1);
                entity.HasIndex(e => e.DeviceNumber).IsUnique();
            });

            modelBuilder.Entity<ProDistributionPrinciple>(entity =>
            {
                entity.ToTable("pro_distribution_principles");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PrincipleName).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.DistributionRules).HasMaxLength(2000);
                entity.Property(e => e.CreateDate).HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdateDate).HasDefaultValueSql("NOW()");
                entity.Property(e => e.Status).HasDefaultValue(1);
                entity.Property(e => e.Notes).HasMaxLength(1000);
            });
            modelBuilder.Entity<ProDistributionProvider>(entity =>
            {
                entity.ToTable("pro_distribution_providers");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ProviderCode).HasMaxLength(50).IsRequired();
                entity.Property(e => e.QueueNumber).IsRequired();
                entity.HasIndex(e => new { e.PrincipleId, e.QueueNumber }).IsUnique();
                entity.HasOne(e => e.Principle)
                      .WithMany(p => p.Providers)
                      .HasForeignKey(e => e.PrincipleId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<ProDistributionProviderNetwork>(entity =>
            {
                entity.ToTable("pro_distribution_provider_networks");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.NetworkName).HasMaxLength(200).IsRequired();
                entity.HasOne(e => e.ProDistributionProvider)
                      .WithMany(p => p.Networks)
                      .HasForeignKey(e => e.ProDistributionProviderId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<EmployeeJournal>(entity =>
            {
                entity.ToTable("EmployeeJournals", t =>
                {
                    t.HasCheckConstraint("CK_EmployeeJournals_OneSide", "((Credit > 0 AND Debit = 0) OR (Debit > 0 AND Credit = 0))");
                    t.HasCheckConstraint("CK_EmployeeJournals_Deposit", "((IsDeposit = 0 AND ISNULL(DepositAmount,0) = 0) OR (IsDeposit = 1 AND ISNULL(DepositAmount,0) > 0))");
                });
                entity.HasIndex(e => new { e.EmployeeId, e.Date })
                      .HasDatabaseName("IX_EmployeeJournals_Employee_Date");
                entity.HasIndex(e => e.Date)
                      .HasDatabaseName("IX_EmployeeJournals_Date");
                entity.Property<decimal>("Difference")
                      .HasComputedColumnSql("[Debit] - [Credit]", stored: true);
            });

            modelBuilder.Entity<AccountingEntry>(entity =>
            {
                entity.ToTable("accounting_entries");
            });

            modelBuilder.Entity<AccountTransfer>(entity =>
            {
                entity.ToTable("account_transfers");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
                entity.HasOne(e => e.Employee)
                      .WithMany()
                      .HasForeignKey(e => e.EmployeeId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<BlacklistEntry>(entity =>
            {
                entity.ToTable("blacklist_entries");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).UseIdentityByDefaultColumn();
                entity.Property(e => e.Phone).HasMaxLength(30).IsRequired();
                entity.Property(e => e.Reason).HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.CreatedBy).HasMaxLength(100);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
                entity.HasIndex(e => e.Phone).IsUnique().HasDatabaseName("ix_blacklist_phone");
            });

            modelBuilder.Entity<CustomerJournal>(entity =>
            {
                entity.ToTable("customer_journals", t =>
                {
                    t.HasCheckConstraint("chk_credit_debit", "credit >= 0 AND debit >= 0");
                    t.HasCheckConstraint("chk_not_both_zero", "credit <> 0 OR debit <> 0");
                });
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CustomerId)
                      .HasColumnName("customer_id")
                      .IsRequired();
                entity.Property(e => e.Date)
                      .HasColumnName("journal_date")
                      .IsRequired();
                entity.Property(e => e.Credit)
                      .HasColumnName("credit")
                      .HasColumnType("numeric(18,2)")
                      .HasDefaultValue(0);
                entity.Property(e => e.Debit)
                      .HasColumnName("debit")
                      .HasColumnType("numeric(18,2)")
                      .HasDefaultValue(0);
                entity.Property(e => e.CurrencyId)
                      .HasColumnName("currency_id")
                      .IsRequired();
                entity.Property(e => e.SourceId)
                      .HasColumnName("source_id")
                      .IsRequired();
                entity.Property(e => e.Note)
                      .HasColumnName("note");
                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasDefaultValueSql("NOW()")
                      .ValueGeneratedOnAdd();
                entity.Property(e => e.CreatedBy)
                      .HasColumnName("created_by")
                      .HasMaxLength(100);
                entity.HasOne(e => e.Customer)
                      .WithMany()
                      .HasForeignKey(e => e.CustomerId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Currency)
                      .WithMany()
                      .HasForeignKey(e => e.CurrencyId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne<Account>()
                      .WithMany()
                      .HasForeignKey(e => e.SourceId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(e => e.CustomerId)
                      .HasDatabaseName("idx_customer_journals_customer");
                entity.HasIndex(e => e.Date)
                      .HasDatabaseName("idx_customer_journals_date");
                entity.HasIndex(e => e.CurrencyId)
                      .HasDatabaseName("idx_customer_journals_currency");
                entity.HasIndex(e => e.SourceId)
                      .HasDatabaseName("idx_customer_journals_source");
            });

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("employees");
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.PhoneNumber).IsUnique();
                entity.HasIndex(e => e.Username).IsUnique();
            });

            modelBuilder.Entity<Module>(entity =>
            {
                entity.ToTable("modules");
                entity.HasKey(m => m.Id);
                entity.HasIndex(m => m.Key).IsUnique();
            });

            modelBuilder.Entity<AppAction>(entity =>
            {
                entity.ToTable("actions");
                entity.HasKey(a => a.Id);
                entity.HasIndex(a => a.Code).IsUnique();
            });

            modelBuilder.Entity<Permission>(entity =>
            {
                entity.ToTable("permissions");
                entity.HasKey(p => p.Id);
                entity.HasIndex(p => new { p.ModuleId, p.Code }).IsUnique();
                entity.HasOne<Module>()
                      .WithMany()
                      .HasForeignKey(p => p.ModuleId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne<AppAction>()
                      .WithMany()
                      .HasForeignKey(p => p.ActionId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<SimSlide>(entity =>
            {
                entity.ToTable("sim_slides");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SlideNumber).HasMaxLength(50);
                entity.Property(e => e.Password).HasMaxLength(100);
                entity.Property(e => e.Network).HasMaxLength(100);
                entity.Property(e => e.Device).HasMaxLength(200);
                entity.Property(e => e.EmployeeName).HasMaxLength(200);
                entity.Property(e => e.AccountNumber).HasMaxLength(100);
                entity.Property(e => e.AccountName).HasMaxLength(200);
                entity.Property(e => e.MinAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Balance).HasColumnType("decimal(18,2)");
                entity.Property(e => e.MinAutoFeedBalance).HasColumnType("decimal(18,2)");
                entity.Property(e => e.BalanceQueryCode).HasMaxLength(200);
                entity.Property(e => e.PaymentDialCode).HasMaxLength(300);
                entity.Property(e => e.ContactType).HasMaxLength(20);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("NOW()");
                entity.HasIndex(e => e.SlideNumber).HasDatabaseName("idx_sim_slides_number");
            });

            modelBuilder.Entity<WhatsAppMessageFormatting>(entity =>
            {
                entity.ToTable("whatsapp_message_formattings");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.MessageTitle).HasColumnName("message_title").HasMaxLength(250);
                entity.Property(e => e.MessageContent).HasColumnName("message_content").HasColumnType("text").IsRequired();
                entity.Property(e => e.MessageType).HasColumnName("message_type").HasMaxLength(100).IsRequired();
                entity.Property(e => e.CreateDate).HasColumnName("create_date").HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdateDate).HasColumnName("update_date").HasDefaultValueSql("NOW()");
                entity.Property(e => e.Status).HasColumnName("status").HasDefaultValue(1);
                entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(1000);
                entity.HasIndex(e => e.MessageType).HasDatabaseName("ix_wa_msg_fmt_type");
            });

            modelBuilder.Entity<SmartWhatsAppResponse>(entity =>
            {
                entity.ToTable("smart_whatsapp_responses");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.Keyword).HasColumnName("keyword").HasMaxLength(250);
                entity.Property(e => e.Response).HasColumnName("response").HasColumnType("text").IsRequired();
                entity.Property(e => e.Category).HasColumnName("category").HasMaxLength(100);
                entity.Property(e => e.CreateDate).HasColumnName("create_date").HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdateDate).HasColumnName("update_date").HasDefaultValueSql("NOW()");
                entity.Property(e => e.Status).HasColumnName("status").HasDefaultValue(1);
                entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(1000);
                entity.HasIndex(e => e.Keyword).HasDatabaseName("ix_smart_wa_keyword");
            });

            modelBuilder.Entity<WhatsAppMarketingCampaign>(entity =>
            {
                entity.ToTable("whatsapp_marketing_campaigns");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.CampaignName).HasColumnName("campaign_name").HasMaxLength(250).IsRequired();
                entity.Property(e => e.Message).HasColumnName("message").HasColumnType("text").IsRequired();
                entity.Property(e => e.TargetGroup).HasColumnName("target_group").HasMaxLength(100);
                entity.Property(e => e.Whatsapp).HasColumnName("whatsapp").HasMaxLength(50);
                entity.Property(e => e.ScheduleDate).HasColumnName("schedule_date");
                entity.Property(e => e.Status).HasColumnName("status").HasDefaultValue(1);
                entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(1000);
                entity.HasIndex(e => e.CampaignName).HasDatabaseName("ix_wa_marketing_campaign_name");
            });

            modelBuilder.Entity<HRSetting>(entity =>
            {
                entity.ToTable("hr_settings");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.SettingKey).HasColumnName("setting_key").HasMaxLength(100).IsRequired();
                entity.Property(e => e.SettingName).HasColumnName("setting_name").HasMaxLength(200);
                entity.Property(e => e.SettingValue).HasColumnName("setting_value").HasColumnType("text");
                entity.Property(e => e.SettingType).HasColumnName("setting_type").HasMaxLength(50).HasDefaultValue("text");
                entity.Property(e => e.Description).HasColumnName("description").HasColumnType("text");
                entity.Property(e => e.IsActive).HasColumnName("is_active").HasDefaultValue(true);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                entity.Property(e => e.CreatedBy).HasColumnName("created_by").HasMaxLength(100);
                entity.HasIndex(e => e.SettingKey).IsUnique().HasDatabaseName("ix_hr_settings_key");
            });
            
            modelBuilder.Entity<Glory77.Models.EmployeeShiftSchedule>(entity =>
            {
                entity.ToTable("employee_shift_schedules");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
                entity.Property(e => e.MonthlySalary).HasColumnName("monthly_salary").HasColumnType("numeric(18,2)");
                entity.Property(e => e.SatShifts).HasColumnName("sat_shifts").HasColumnType("text");
                entity.Property(e => e.SunShifts).HasColumnName("sun_shifts").HasColumnType("text");
                entity.Property(e => e.MonShifts).HasColumnName("mon_shifts").HasColumnType("text");
                entity.Property(e => e.TueShifts).HasColumnName("tue_shifts").HasColumnType("text");
                entity.Property(e => e.WedShifts).HasColumnName("wed_shifts").HasColumnType("text");
                entity.Property(e => e.ThuShifts).HasColumnName("thu_shifts").HasColumnType("text");
                entity.Property(e => e.FriShifts).HasColumnName("fri_shifts").HasColumnType("text");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                entity.HasIndex(e => new { e.EmployeeId }).HasDatabaseName("ix_shift_employee_id");
            });
            
            modelBuilder.Entity<AttendanceRecord>(entity =>
            {
                entity.ToTable("attendance_records");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
                entity.Property(e => e.EmployeeName).HasColumnName("employee_name").HasMaxLength(200);
                entity.Property(e => e.Period).HasColumnName("period").HasMaxLength(50);
                entity.Property(e => e.WorkHours).HasColumnName("work_hours").HasColumnType("text");
                entity.Property(e => e.ImposedHours).HasColumnName("imposed_hours").HasColumnType("numeric(18,2)");
                entity.Property(e => e.AbsentHours).HasColumnName("absent_hours").HasColumnType("numeric(18,2)");
                entity.Property(e => e.Date).HasColumnName("date");
                entity.Property(e => e.CheckIn).HasColumnName("check_in").HasMaxLength(20);
                entity.Property(e => e.CheckOut).HasColumnName("check_out").HasMaxLength(20);
                entity.Property(e => e.DeviceNo).HasColumnName("device_no").HasMaxLength(50);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                entity.HasIndex(e => new { e.EmployeeId, e.Date }).HasDatabaseName("ix_attendance_emp_date");
            });

            modelBuilder.Entity<EmployeePermissionLink>(entity =>
            {
                entity.ToTable("employee_permissions");
                entity.HasKey(ep => new { ep.EmployeeId, ep.PermissionId });
                entity.HasOne<Employee>()
                      .WithMany()
                      .HasForeignKey(ep => ep.EmployeeId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne<Permission>()
                      .WithMany()
                      .HasForeignKey(ep => ep.PermissionId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<UserPermissionLink>(entity =>
            {
                entity.ToTable("user_permissions");
                entity.HasKey(up => new { up.UserId, up.PermissionId });
                entity.HasOne<User>()
                      .WithMany()
                      .HasForeignKey(up => up.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne<Permission>()
                      .WithMany()
                      .HasForeignKey(up => up.PermissionId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PermissionExtra>(entity =>
            {
                entity.ToTable("permission_extras");
                entity.HasKey(pe => pe.Id);
                entity.HasOne<Permission>()
                      .WithMany()
                      .HasForeignKey(pe => pe.PermissionId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ReservedAccountRule>(entity =>
            {
                entity.ToTable("ReservedAccountRules");
                entity.HasKey(r => r.Id);
                entity.Property(r => r.AccountName).HasMaxLength(255).IsRequired();
                entity.Property(r => r.ForcedAccountNumber).HasMaxLength(50).IsRequired();
                entity.Property(r => r.Description).HasMaxLength(1000);
                entity.Property(r => r.CreatedAt).HasDefaultValueSql("NOW()");
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("customers");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired();
                
                entity.HasOne(e => e.Agent)
                      .WithMany()
                      .HasForeignKey(e => e.AgentId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(x => x.Balance).HasPrecision(18, 2);
                entity.Property(x => x.LoanAmount).HasPrecision(18, 2);
                entity.Property(x => x.InsuranceAmount).HasPrecision(18, 2);
            });

            modelBuilder.Entity<Account>(entity =>
            {
                entity.ToTable("Accounts");
                entity.HasKey(a => a.Id);
                entity.Property(a => a.Currency).HasMaxLength(10);
                entity.Property(a => a.Username).HasMaxLength(100);
                entity.Property(a => a.PasswordHash).HasMaxLength(255);
                entity.Property(a => a.CreatedAt).HasDefaultValueSql("NOW()");

                entity.HasIndex(a => new { a.CustomerId, a.ParentId, a.Currency })
                      .IsUnique();

                entity.HasOne<Customer>()
                      .WithMany()
                      .HasForeignKey(a => a.CustomerId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(a => a.Parent)
                      .WithMany()
                      .HasForeignKey(a => a.ParentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
            
            modelBuilder.Entity<NetworkProvider>(entity =>
            {
                entity.ToTable("network_providers");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).HasMaxLength(100).IsRequired();
                entity.HasIndex(p => p.Name).IsUnique();
                entity.Property(p => p.DisplayName).HasMaxLength(150);
                entity.Property(p => p.IsDirect).HasDefaultValue(true);
                entity.Property(p => p.SortOrder).HasDefaultValue(0);
                entity.Property(p => p.IsActive).HasDefaultValue(true);
                entity.HasOne<Account>()
                      .WithMany()
                      .HasForeignKey(p => p.ClearingAccountId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<Account>()
                      .WithMany()
                      .HasForeignKey(p => p.FeesAccountId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<YouCategory>(entity =>
            {
                entity.ToTable("you_categories");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Category).HasMaxLength(200).IsRequired();
                entity.Property(c => c.Price).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(c => c.BindingAmount).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(c => c.ProviderBindingNumber).HasMaxLength(100);
                entity.Property(c => c.RobotFlag).IsRequired().HasDefaultValue(0);
                entity.Property(c => c.Quantity).IsRequired();
                entity.Property(c => c.UnitPrice).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(c => c.ExcludedProviders).HasMaxLength(500);
                entity.Property(c => c.CreatedAt).HasDefaultValueSql("NOW()");
                entity.Property(c => c.CreatedBy).HasMaxLength(100);
                entity.Property(c => c.UpdatedBy).HasMaxLength(100);
                entity.HasIndex(c => c.Category).HasDatabaseName("idx_you_categories_category");
            });

            modelBuilder.Entity<YouPackage>(entity =>
            {
                entity.ToTable("you_packages");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.PackageName).HasMaxLength(200).IsRequired();
                entity.Property(p => p.Price).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(p => p.CallCode).HasMaxLength(200).IsRequired();
                entity.Property(p => p.Internet).HasMaxLength(100);
                entity.Property(p => p.Sms).HasMaxLength(100);
                entity.Property(p => p.Calls).HasMaxLength(100);
                entity.Property(p => p.Description).HasMaxLength(500);
                entity.Property(p => p.ProviderAmount6).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(p => p.ProviderBinding6).HasMaxLength(100).IsRequired();
                entity.Property(p => p.ProviderBinding7).HasMaxLength(100).IsRequired();
                entity.Property(p => p.ProviderBindingF).HasMaxLength(100).IsRequired();
                entity.Property(p => p.PackageNameF).HasMaxLength(200).IsRequired();
                entity.Property(p => p.ProviderBinding8).HasMaxLength(100).IsRequired();
                entity.Property(p => p.MainCategory).HasMaxLength(100);
                entity.Property(p => p.UnifiedCode).HasMaxLength(100);
                entity.Property(p => p.ConvertToRobot).IsRequired().HasDefaultValue(0);
                entity.Property(p => p.PriceIncrease).IsRequired().HasDefaultValue(0);
                entity.Property(p => p.Quantity).IsRequired();
                entity.Property(p => p.UnitPrice).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(p => p.ExcludedProviders).HasMaxLength(500);
                entity.Property(p => p.CreatedAt).HasDefaultValueSql("NOW()");
                entity.Property(p => p.CreatedBy).HasMaxLength(100);
                entity.Property(p => p.UpdatedBy).HasMaxLength(100);
                entity.HasIndex(p => p.PackageName).HasDatabaseName("idx_you_packages_name");
                entity.HasIndex(p => p.CategoryId).HasDatabaseName("idx_you_packages_category");
                entity.HasIndex(p => p.UnifiedCode).HasDatabaseName("idx_you_packages_unified_code");
                entity.HasOne<YouCategory>()
                      .WithMany()
                      .HasForeignKey(p => p.CategoryId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<WifiPackage>(entity =>
            {
                entity.ToTable("wifi_packages");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.PackageName).HasMaxLength(200).IsRequired();
                entity.Property(p => p.Price).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(p => p.CallCode).HasMaxLength(200).IsRequired();
                entity.Property(p => p.Internet).HasMaxLength(100);
                entity.Property(p => p.Sms).HasMaxLength(100);
                entity.Property(p => p.Calls).HasMaxLength(100);
                entity.Property(p => p.Description).HasMaxLength(500);
                entity.Property(p => p.ProviderAmount6).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(p => p.ProviderBinding6).HasMaxLength(100).IsRequired();
                entity.Property(p => p.ProviderBinding7).HasMaxLength(100).IsRequired();
                entity.Property(p => p.ProviderBindingF).HasMaxLength(100).IsRequired();
                entity.Property(p => p.PackageNameF).HasMaxLength(200).IsRequired();
                entity.Property(p => p.ProviderBinding8).HasMaxLength(100).IsRequired();
                entity.Property(p => p.MainCategory).HasMaxLength(100);
                entity.Property(p => p.UnifiedCode).HasMaxLength(100);
                entity.Property(p => p.ConvertToRobot).IsRequired().HasDefaultValue(0);
                entity.Property(p => p.PriceIncrease).IsRequired().HasDefaultValue(0);
                entity.Property(p => p.Quantity).IsRequired();
                entity.Property(p => p.UnitPrice).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(p => p.ExcludedProviders).HasMaxLength(500);
                entity.Property(p => p.CreatedAt).HasDefaultValueSql("NOW()");
                entity.Property(p => p.CreatedBy).HasMaxLength(100);
                entity.Property(p => p.UpdatedBy).HasMaxLength(100);
                entity.HasIndex(p => p.PackageName).HasDatabaseName("idx_wifi_packages_name");
                entity.HasIndex(p => p.CategoryId).HasDatabaseName("idx_wifi_packages_category");
                entity.HasIndex(p => p.UnifiedCode).HasDatabaseName("idx_wifi_packages_unified_code");
                entity.HasOne<YouCategory>()
                      .WithMany()
                      .HasForeignKey(p => p.CategoryId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<BaqatWifi>(entity =>
            {
                entity.ToTable("baqat_wifi", "public");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.PackageName).HasMaxLength(200).IsRequired();
                entity.Property(p => p.Price).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(p => p.UnifiedCode).HasMaxLength(100);
                entity.Property(p => p.CallCode).HasMaxLength(200).IsRequired();
                entity.Property(p => p.Quantity).IsRequired();
                entity.Property(p => p.UnitPrice).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(p => p.Sms).HasMaxLength(100);
                entity.Property(p => p.Calls).HasMaxLength(100);
                entity.Property(p => p.Internet).HasMaxLength(100);
                entity.Property(p => p.CreatedAt).HasDefaultValueSql("NOW()");
                entity.HasIndex(p => p.PackageName).HasDatabaseName("idx_baqat_wifi_name");
                entity.HasIndex(p => p.UnifiedCode).HasDatabaseName("idx_baqat_wifi_unified_code");
            });
            
            modelBuilder.Entity<PricingRatioByAmount>(entity =>
            {
                entity.ToTable("pricing_ratios_by_amount");
                entity.HasKey(r => r.Id);
                entity.Property(r => r.GroupName).HasMaxLength(200).HasColumnName("group_name");
                entity.Property(r => r.ServiceName).HasMaxLength(200).HasColumnName("service_name");
                entity.Property(r => r.Network).HasMaxLength(100).HasColumnName("network");
                entity.Property(r => r.MinAmount).HasColumnType("decimal(18,2)").HasColumnName("min_amount");
                entity.Property(r => r.MaxAmount).HasColumnType("decimal(18,2)").HasColumnName("max_amount");
                entity.Property(r => r.Mobile).HasColumnType("decimal(18,4)").HasColumnName("mobile");
                entity.Property(r => r.YOU).HasColumnType("decimal(18,4)").HasColumnName("you");
                entity.Property(r => r.YOUPackages).HasColumnType("decimal(18,4)").HasColumnName("you_packages");
                entity.Property(r => r.Safafon).HasColumnType("decimal(18,4)").HasColumnName("safafon");
                entity.Property(r => r.WiFi).HasColumnType("decimal(18,4)").HasColumnName("wifi");
                entity.Property(r => r.MobileWholesale).HasColumnType("decimal(18,4)").HasColumnName("mobile_wholesale");
                entity.Property(r => r.YOUWholesale).HasColumnType("decimal(18,4)").HasColumnName("you_wholesale");
                entity.Property(r => r.SafafonWholesale).HasColumnType("decimal(18,4)").HasColumnName("safafon_wholesale");
                entity.Property(r => r.Internet).HasColumnType("decimal(18,4)").HasColumnName("internet");
                entity.Property(r => r.Landline).HasColumnType("decimal(18,4)").HasColumnName("landline");
                entity.Property(r => r.MobileRecharge).HasColumnType("decimal(18,4)").HasColumnName("mobile_recharge");
                entity.Property(r => r.MoneyTransfer).HasColumnType("decimal(18,4)").HasColumnName("money_transfer");
                entity.HasIndex(r => r.GroupName).HasDatabaseName("idx_pricing_ratios_group");
                entity.HasIndex(r => r.ServiceName).HasDatabaseName("idx_pricing_ratios_service");
                entity.HasIndex(r => r.Network).HasDatabaseName("idx_pricing_ratios_network");
            });
            
            modelBuilder.Entity<CommissionRatioGroup>(entity =>
            {
                entity.ToTable("commission_ratio_groups");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.GroupName).HasMaxLength(200).IsRequired();
                entity.Property(e => e.PricingGroupName).HasMaxLength(200);
                entity.Property(e => e.AmountFrom).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(e => e.AmountTo).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(e => e.Mobile).HasColumnType("decimal(18,4)");
                entity.Property(e => e.Mtn).HasColumnType("decimal(18,4)");
                entity.Property(e => e.Sabafon).HasColumnType("decimal(18,4)");
                entity.Property(e => e.Y).HasColumnType("decimal(18,4)");
                entity.Property(e => e.MobileWholesale).HasColumnType("decimal(18,4)");
                entity.Property(e => e.MtnWholesale).HasColumnType("decimal(18,4)");
                entity.Property(e => e.SabafonWholesale).HasColumnType("decimal(18,4)");
                entity.Property(e => e.LandlineInternet).HasColumnType("decimal(18,4)");
                entity.Property(e => e.Phone).HasColumnType("decimal(18,4)");
                entity.Property(e => e.SabafonSouth).HasColumnType("decimal(18,4)");
                entity.Property(e => e.AdenNet).HasColumnType("decimal(18,4)");
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.RatioPercentage).HasColumnType("decimal(18,4)").HasDefaultValue(0);
                entity.Property(e => e.CreateDate).HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdateDate).HasDefaultValueSql("NOW()");
                entity.Property(e => e.Status).HasDefaultValue(1);
                entity.Property(e => e.Notes).HasMaxLength(1000);
                entity.HasIndex(e => new { e.GroupName, e.AmountFrom, e.AmountTo }).HasDatabaseName("ix_crg_group_amount_range");
            });
            
            modelBuilder.Entity<CashBox>(entity =>
            {
                // ⚠️ مهم: تأكد من أن الجدول موجود باسم "cash_boxes" (lowercase) في قاعدة البيانات
                // إذا كان الجدول باسم "CashBoxes" أو أي اسم آخر، قم بتشغيل سكريبت fix_cash_boxes_table.sql
                // أو check_and_fix_cash_boxes.sql لإعادة تسمية الجدول
                entity.ToTable("cash_boxes");
                entity.HasKey(cb => cb.Id);
                entity.Property(cb => cb.Name).HasMaxLength(200).IsRequired();
                entity.Property(cb => cb.Code).HasMaxLength(50);
                entity.Property(cb => cb.Description).HasMaxLength(500);
                entity.HasOne<Account>(cb => cb.Account)
                      .WithMany()
                      .HasForeignKey(cb => cb.AccountId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(cb => cb.Code).HasDatabaseName("idx_cash_boxes_code");
            });
            
            modelBuilder.Entity<AccountTransfer>(entity =>
            {
                entity.ToTable("account_transfers");
                entity.HasKey(t => t.Id);
                entity.Property(t => t.FromAccount).HasMaxLength(150).IsRequired();
                entity.Property(t => t.ToAccount).HasMaxLength(150).IsRequired();
                entity.Property(t => t.Amount).HasColumnType("numeric");
                entity.Property(t => t.Statement).HasMaxLength(500);
                entity.Property(t => t.TransferDate)
                      .HasColumnType("timestamp without time zone")
                      .HasColumnName("transfer_date");
                entity.Property(t => t.CreatedAt)
                      .HasColumnType("timestamp without time zone")
                      .HasColumnName("created_at");
            });
            
            modelBuilder.Entity<TrustedCustomer>(entity =>
            {
                entity.ToTable("trusted_customers");
                entity.HasKey(t => t.Id);
                entity.Property(t => t.RegNo).HasMaxLength(100);
                entity.Property(t => t.RegType).HasMaxLength(100);
                entity.Property(t => t.RegPlace).HasMaxLength(200);
                entity.Property(t => t.PicFront).HasMaxLength(255);
                entity.Property(t => t.PicBack).HasMaxLength(255);
                entity.Property(t => t.PicSelfie).HasMaxLength(255);
                entity.Property(t => t.RegDate)
                      .HasColumnType("timestamp with time zone");
                entity.Property(t => t.BirthDate)
                      .HasColumnType("timestamp with time zone");
                entity.Property(t => t.CreatedAt)
                      .HasColumnType("timestamp with time zone")
                      .HasDefaultValueSql("NOW()");
                entity.HasOne<Customer>()
                      .WithMany()
                      .HasForeignKey(t => t.CustomerId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            
            modelBuilder.Entity<ServiceCategory>(entity =>
            {
                entity.ToTable("service_categories");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).UseIdentityByDefaultColumn();
                entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Network).HasMaxLength(100).IsRequired();
                entity.Property(e => e.DisplayType).HasMaxLength(20).IsRequired();
                entity.Property(e => e.IconClass).HasMaxLength(120);
                entity.Property(e => e.IconColor).HasMaxLength(20);
                entity.Property(e => e.IconBgColor).HasMaxLength(20);
                entity.Property(e => e.TextColor).HasMaxLength(20);
                entity.Property(e => e.TextBgColor).HasMaxLength(20);
                entity.Property(e => e.ImagePath).HasColumnName("image_path");
                entity.Property(e => e.GameNotes).HasColumnName("game_notes");
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.Property(e => e.SortOrder).HasColumnName("sort_order");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                entity.HasIndex(e => e.Name).HasDatabaseName("ix_service_categories_name");
                entity.HasIndex(e => e.Network).HasDatabaseName("ix_service_categories_network");
            });

            modelBuilder.Entity<ServiceCategoryService>(entity =>
            {
                entity.ToTable("service_category_services");
                entity.HasKey(e => new { e.CategoryId, e.ServiceId });
                entity.HasOne(e => e.Category)
                      .WithMany(c => c.CategoryServices)
                      .HasForeignKey(e => e.CategoryId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Service)
                      .WithMany(s => s.CategoryServices)
                      .HasForeignKey(e => e.ServiceId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(e => e.ServiceId).HasDatabaseName("ix_scs_service_id");
            });
            
            modelBuilder.Entity<SystemConnectionNetwork>(entity =>
            {
                entity.ToTable("system_connection_networks");
                entity.HasKey(n => n.Id);
                entity.Property(n => n.Name).HasMaxLength(250).IsRequired();
                entity.HasOne(n => n.SystemConnection)
                      .WithMany(c => c.Networks)
                      .HasForeignKey(n => n.SystemConnectionId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Game>(entity =>
            {
                entity.ToTable("games");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).UseIdentityByDefaultColumn();
                entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<ServiceCategoryGame>(entity =>
            {
                entity.ToTable("service_category_games");
                entity.HasKey(e => new { e.CategoryId, e.GameId });
                entity.HasOne(e => e.Category)
                      .WithMany(c => c.CategoryGames)
                      .HasForeignKey(e => e.CategoryId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Game)
                      .WithMany(g => g.CategoryGames)
                      .HasForeignKey(e => e.GameId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Service>(entity =>
            {
                entity.ToTable("services");
                entity.Property(e => e.Id).UseIdentityByDefaultColumn();
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(250).IsRequired();
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            });

            modelBuilder.Entity<CustomerUser>(entity =>
            {
                entity.ToTable("CustomerUsers");
                entity.HasIndex(u => u.Username).IsUnique();
                entity.HasOne(u => u.Customer)
                      .WithOne(c => c.User)
                      .HasForeignKey<CustomerUser>(u => u.CustomerId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<CustomerDevice>(entity =>
            {
                entity.ToTable("CustomerDevices");
                entity.HasOne(d => d.Customer)
                      .WithMany(c => c.Devices)
                      .HasForeignKey(d => d.CustomerId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<CustomerIpDomain>(entity =>
            {
                entity.ToTable("CustomerIpDomains");
                entity.HasOne(d => d.Customer)
                      .WithMany(c => c.IpDomains)
                      .HasForeignKey(d => d.CustomerId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            
            modelBuilder.Entity<WebDevice>(entity =>
            {
                entity.ToTable("web_devices");
                entity.HasKey(w => w.Id);
                entity.Property(w => w.DeviceTypeId).HasColumnName("device_type_id");
                entity.Property(w => w.DeviceType).HasColumnName("device_type");
                entity.Property(w => w.SerialNumber).HasColumnName("serial_number");
                entity.Property(w => w.PurchaseDate).HasColumnName("purchase_date");
                entity.Property(w => w.WarrantyExpiryDate).HasColumnName("warranty_expiry_date");
                entity.Property(w => w.Status).HasColumnName("status");
                entity.Property(w => w.Notes).HasColumnName("notes");
            });

            modelBuilder.Entity<MessageFormatting>(entity =>
            {
                entity.ToTable("message_formattings");
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Id)
                      .HasColumnName("id")
                      .ValueGeneratedOnAdd();
                entity.Property(m => m.MessageTitle)
                      .HasColumnName("message_title")
                      .HasMaxLength(150)
                      .IsRequired();
                entity.Property(m => m.MessageContent)
                      .HasColumnName("message_content")
                      .HasColumnType("text")
                      .IsRequired();
                entity.Property(m => m.MessageType)
                      .HasColumnName("message_type")
                      .HasMaxLength(100);
                entity.Property(m => m.Status)
                      .HasColumnName("status")
                      .HasDefaultValue(1);
                entity.Property(m => m.Notes)
                      .HasColumnName("notes")
                      .HasMaxLength(500);
                entity.Property(m => m.CreateDate)
                      .HasColumnName("create_date")
                      .HasColumnType("timestamp with time zone");
                entity.Property(m => m.UpdateDate)
                      .HasColumnName("update_date")
                      .HasColumnType("timestamp with time zone");
                entity.HasIndex(m => m.MessageTitle)
                      .HasDatabaseName("idx_message_formattings_title");
            });

            modelBuilder.Entity<MessageWhatsAppDevice>(entity =>
            {
                entity.ToTable("message_whatsapp_devices");
                entity.HasKey(d => d.Id);
                entity.Property(d => d.Id)
                      .HasColumnName("id")
                      .ValueGeneratedOnAdd();
                entity.Property(d => d.DeviceNumber)
                      .HasColumnName("device_number")
                      .HasMaxLength(100)
                      .IsRequired();
                entity.Property(d => d.PhoneNumber)
                      .HasColumnName("phone_number")
                      .HasMaxLength(50);
                entity.Property(d => d.QueueNumber)
                      .HasColumnName("queue_number");
                entity.Property(d => d.Status)
                      .HasColumnName("status")
                      .HasDefaultValue(1);
                entity.Property(d => d.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("timestamp with time zone")
                      .HasDefaultValueSql("NOW()");
                entity.Property(d => d.Notes)
                      .HasColumnName("notes")
                      .HasMaxLength(500);
                entity.HasIndex(d => d.DeviceNumber)
                      .IsUnique()
                      .HasDatabaseName("ux_whatsapp_devices_device_number");
            });

            modelBuilder.Entity<CustomerServicePermission>(entity =>
            {
                entity.ToTable("CustomerServicePermissions");
                entity.HasKey(p => new { p.CustomerId, p.ServiceKey });
                entity.HasOne(p => p.Customer)
                      .WithMany(c => c.ServicePermissions)
                      .HasForeignKey(p => p.CustomerId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Currency>(entity =>
            {
                entity.ToTable("currencies");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired().HasMaxLength(10);
                entity.HasIndex(e => e.Code).IsUnique();
                entity.Property(e => e.NameAr).IsRequired().HasMaxLength(100);
                entity.Property(e => e.NameEn).HasMaxLength(100);
                entity.Property(e => e.Symbol).HasMaxLength(10);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");

                entity.HasData(
                    new Currency { Id = 1, Code = "YER_OLD", NameAr = "ريال يمني", NameEn = "Yemeni Rial (Old)", Symbol = "﷼", IsActive = true, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                    new Currency { Id = 2, Code = "YER_NEW", NameAr = "الريال الجديد اليمني", NameEn = "Yemeni Rial (New)", Symbol = "﷼", IsActive = true, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                    new Currency { Id = 3, Code = "SAR", NameAr = "ريال سعودي", NameEn = "Saudi Riyal", Symbol = "SAR", IsActive = true, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                    new Currency { Id = 4, Code = "USD", NameAr = "دولار أمريكي", NameEn = "US Dollar", Symbol = "$", IsActive = true, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
                );
            });
            
            modelBuilder.Entity<JournalEntryDetail>(entity =>
            {
                entity.ToTable("JournalEntryDetails");
                entity.HasKey(d => d.Id);
                entity.HasOne<JournalEntry>()
                      .WithMany(j => j.Details)
                      .HasForeignKey(d => d.JournalEntryId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne<Account>()
                      .WithMany()
                      .HasForeignKey(d => d.AccountId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne<FeedingVoucher>()
                      .WithMany()
                      .HasForeignKey(d => d.VoucherId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne<Customer>()
                      .WithMany()
                      .HasForeignKey(d => d.CustomerId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.Property(d => d.Currency).HasMaxLength(10);
                entity.Property(d => d.CostCenter).HasMaxLength(150);
                entity.Property(d => d.LineDescription).HasMaxLength(500);
            });
            
            modelBuilder.Entity<Voucher>(entity =>
            {
                entity.ToTable("vouchers");
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.VoucherNumber)
                    .IsRequired()
                    .HasMaxLength(50);
                
                entity.Property(e => e.VoucherType)
                    .HasMaxLength(50);
                
                entity.Property(e => e.Reference)
                    .HasMaxLength(100);
                
                entity.Property(e => e.Statement)
                    .HasMaxLength(500);
                
                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(100);
                
                entity.HasMany(e => e.Entries)
                    .WithOne(d => d.Voucher)
                    .HasForeignKey(d => d.VoucherId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            modelBuilder.Entity<VoucherEntry>(entity =>
            {
                entity.ToTable("voucher_entries");
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.AccountType)
                    .HasMaxLength(50);
                
                entity.Property(e => e.Currency)
                    .HasMaxLength(10);
                
                entity.Property(e => e.CostCenter)
                    .HasMaxLength(100);
                
                entity.Property(e => e.Statement)
                    .HasMaxLength(500);
                
                entity.HasOne(d => d.Voucher)
                    .WithMany(p => p.Entries)
                    .HasForeignKey(d => d.VoucherId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            modelBuilder.Entity<VoucherSequence>(entity =>
            {
                entity.ToTable("voucher_sequences");
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.VoucherType)
                    .IsRequired()
                    .HasMaxLength(50);
                
                entity.Property(e => e.Year);
                
                entity.HasIndex(e => new { e.VoucherType, e.Year })
                    .IsUnique();
            });
            
            modelBuilder.Entity<RemittanceCompany>(entity =>
            {
                entity.ToTable("remittance_companies");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
                entity.Property(e => e.LinkNumber).HasMaxLength(100);
                entity.Property(e => e.Direction).HasMaxLength(50);
                entity.Property(e => e.DisableNetwork).HasDefaultValue(false);
                entity.Property(e => e.LinkCategory).HasMaxLength(100);
                entity.Property(e => e.NetworkCategory).HasMaxLength(100);
                entity.Property(e => e.BindingSide).HasMaxLength(100);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // BasicSetting configuration matching PostgreSQL schema
            modelBuilder.Entity<BasicSetting>(entity =>
            {
                entity.ToTable("basic_settings");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).HasColumnName("id");

                // أسماء الأعمدة بنفس SQL
                entity.Property(x => x.SendTransferServiceId).HasColumnName("send_transfer_service_id");
                entity.Property(x => x.ReceiveTransferServiceId).HasColumnName("receive_transfer_service_id");

                entity.Property(x => x.InstantRechargeServiceId).HasColumnName("instant_recharge_service_id");
                entity.Property(x => x.InstantRechargeYemenMobileServiceId).HasColumnName("instant_recharge_yemen_mobile_service_id");
                entity.Property(x => x.InstantRechargeYouServiceId).HasColumnName("instant_recharge_you_service_id");
                entity.Property(x => x.InstantRechargeSabafonServiceId).HasColumnName("instant_recharge_sabafon_service_id");
                entity.Property(x => x.InstantRechargeWaiServiceId).HasColumnName("instant_recharge_wai_service_id");

                entity.Property(x => x.YouPackagesServiceId).HasColumnName("you_packages_service_id");
                entity.Property(x => x.SabafonPackagesServiceId).HasColumnName("sabafon_packages_service_id");
                entity.Property(x => x.SabafonUnitsServiceId).HasColumnName("sabafon_units_service_id");
                entity.Property(x => x.MobileBalanceServiceId).HasColumnName("mobile_balance_service_id");
                entity.Property(x => x.WholesaleServiceId).HasColumnName("wholesale_service_id");

                entity.Property(x => x.FixedDiscountsServiceId).HasColumnName("fixed_discounts_service_id");
                entity.Property(x => x.InternetDiscountsServiceId).HasColumnName("internet_discounts_service_id");

                entity.Property(x => x.MobileWholesaleServiceId).HasColumnName("mobile_wholesale_service_id");
                entity.Property(x => x.SabafonWholesaleServiceId).HasColumnName("sabafon_wholesale_service_id");
                entity.Property(x => x.YouWholesaleServiceId).HasColumnName("you_wholesale_service_id");

                entity.Property(x => x.YemenMobilePackagesServiceId).HasColumnName("yemen_mobile_packages_service_id");
                entity.Property(x => x.FixedPhoneServiceId).HasColumnName("fixed_phone_service_id");
                entity.Property(x => x.LandlineInternetServiceId).HasColumnName("landline_internet_service_id");

                entity.Property(x => x.SabafonSouthPackagesServiceId).HasColumnName("sabafon_south_packages_service_id");
                entity.Property(x => x.InstantRechargeSabafonSouthServiceId).HasColumnName("instant_recharge_sabafon_south_service_id");
                entity.Property(x => x.WifiCardsSalesServiceId).HasColumnName("wifi_cards_sales_service_id");

                entity.Property(x => x.ManualServicesNumbers).HasColumnName("manual_services_numbers");

                entity.Property(x => x.DefaultCommissionAccountId).HasColumnName("default_commission_account_id");
                entity.Property(x => x.TransferBetweenAccountsNumber).HasColumnName("transfer_between_accounts_number");
                entity.Property(x => x.CommissionsAddedByAdminNumber).HasColumnName("commissions_added_by_admin_number");

                entity.Property(x => x.SmsPaymentNumbers).HasColumnName("sms_payment_numbers");
                entity.Property(x => x.SmsPaymentWaitingMinutes).HasColumnName("sms_payment_waiting_minutes");
                entity.Property(x => x.ProviderAmountType).HasColumnName("provider_amount_type");

                entity.Property(x => x.ExchangeFundAccountNumber).HasColumnName("exchange_fund_account_number");
                entity.Property(x => x.FullCardsSalesClientAccountNumber).HasColumnName("full_cards_sales_client_account_number");

                entity.Property(x => x.DesignNumber).HasColumnName("design_number");
                entity.Property(x => x.DefaultCurrency).HasColumnName("default_currency");

                entity.Property(x => x.AlkareemDirectAccountNumbers).HasColumnName("alkareem_direct_account_numbers");
                entity.Property(x => x.AlkareemSouthAccountNumbers).HasColumnName("alkareem_south_account_numbers");
                entity.Property(x => x.AlkareemNorthAccountNumbers).HasColumnName("alkareem_north_account_numbers");

                entity.Property(x => x.AdditionalAmountForSmsPayment).HasColumnName("additional_amount_for_sms_payment");

                entity.Property(x => x.FeederPhone).HasColumnName("feeder_phone");
                entity.Property(x => x.FeederName).HasColumnName("feeder_name");
                entity.Property(x => x.WebAppUrl).HasColumnName("web_app_url");

                entity.Property(x => x.ChatImageUploadToken).HasColumnName("chat_image_upload_token");

                entity.Property(x => x.WhatsappNumbers).HasColumnName("whatsapp_numbers");
                entity.Property(x => x.WhatsappConfirmationDevices).HasColumnName("whatsapp_confirmation_devices");
                entity.Property(x => x.EmployeeLoginNotificationAccounts).HasColumnName("employee_login_notification_accounts");

                entity.Property(x => x.SmsNotificationServices).HasColumnName("sms_notification_services");

                entity.Property(x => x.CreatedAt).HasColumnName("created_at");
                entity.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at");
            });

            modelBuilder.Entity<Glory77.Models.EmployeeDevice>(e =>
            {
                e.ToTable("employee_devices");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.EmployeeId).HasColumnName("employee_id");
                e.Property(x => x.DeviceNumber).HasColumnName("device_number");
                e.Property(x => x.CreatedByEmployeeId).HasColumnName("created_by_employee_id");
                e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
                e.HasIndex(x => new { x.EmployeeId, x.DeviceNumber }).IsUnique();
            });
            
            modelBuilder.Entity<Warehouse>(entity =>
            {
                entity.ToTable("warehouses");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
                entity.Property(e => e.AccountName).HasColumnName("account_name").HasMaxLength(255);
                entity.Property(e => e.AccountNumber).HasColumnName("account_number").HasMaxLength(100);
                entity.Property(e => e.IsMainDirect).HasColumnName("is_main_direct");
                entity.Property(e => e.AccountSource).HasColumnName("account_source").HasMaxLength(255);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
                entity.HasIndex(e => new { e.Name }).HasDatabaseName("ix_warehouses_name");
                entity.HasIndex(e => new { e.AccountNumber }).HasDatabaseName("ix_warehouses_account_number");
            });
            
            modelBuilder.Entity<Backup>(entity =>
            {
                entity.ToTable("backups");
                entity.HasKey(b => b.Id);
                entity.Property(b => b.BackupName).HasMaxLength(500).IsRequired();
                entity.Property(b => b.Description).HasMaxLength(1000);
                entity.Property(b => b.CreateDate).HasDefaultValueSql("NOW()");
                entity.Property(b => b.UpdateDate).HasDefaultValueSql("NOW()");
                entity.Property(b => b.Status).HasDefaultValue(1);
                entity.Property(b => b.Notes).HasMaxLength(2000);
                entity.HasIndex(b => b.BackupName).IsUnique();
            });

            modelBuilder.Entity<MerchantCategory>(entity =>
            {
                entity.ToTable("merchant_categories");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.ItemNumber).HasColumnName("item_number").HasMaxLength(100);
                entity.Property(e => e.ExtraNumbers).HasColumnName("extra_numbers");
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
                entity.Property(e => e.DefaultSalePrice).HasColumnName("default_sale_price").HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(e => e.DefaultPurchasePrice).HasColumnName("default_purchase_price").HasColumnType("decimal(18,2)");
                entity.Property(e => e.NetworkId).HasColumnName("network_id");
                entity.Property(e => e.ServiceId).HasColumnName("service_id");
                entity.Property(e => e.ItemType).HasColumnName("item_type").HasMaxLength(100).IsRequired();
                entity.Property(e => e.DateBased).HasColumnName("date_based");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                entity.HasIndex(e => e.ItemNumber).HasDatabaseName("ix_merchant_categories_item_number");
                entity.HasIndex(e => e.Name).HasDatabaseName("ix_merchant_categories_name");
                entity.HasOne<SystemConnectionNetwork>()
                      .WithMany()
                      .HasForeignKey(e => e.NetworkId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<Service>()
                      .WithMany()
                      .HasForeignKey(e => e.ServiceId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
