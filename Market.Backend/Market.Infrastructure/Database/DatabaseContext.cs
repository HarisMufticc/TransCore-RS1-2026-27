using Market.Application.Abstractions;
using Market.Domain.Entities.Documents;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Notifications;
using Market.Domain.Entities.Settings;
using Market.Domain.Entities.Transport;

namespace Market.Infrastructure.Database;

public partial class DatabaseContext : DbContext, IAppDbContext
{
    public DbSet<MarketUserEntity> Users => Set<MarketUserEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();
    public DbSet<PasswordResetTokenEntity> PasswordResetTokens => Set<PasswordResetTokenEntity>();

    public DbSet<CurrencyEntity> Currencies => Set<CurrencyEntity>();
    public DbSet<ExchangeRateEntity> ExchangeRates => Set<ExchangeRateEntity>();

    public DbSet<ClientEntity> Clients => Set<ClientEntity>();
    public DbSet<DriverEntity> Drivers => Set<DriverEntity>();
    public DbSet<VehicleEntity> Vehicles => Set<VehicleEntity>();
    public DbSet<TransportOrderEntity> TransportOrders => Set<TransportOrderEntity>();
    public DbSet<TransportStatusHistoryEntity> TransportStatusHistories => Set<TransportStatusHistoryEntity>();
    public DbSet<TransportAssignmentHistoryEntity> TransportAssignmentHistories => Set<TransportAssignmentHistoryEntity>();
    public DbSet<CmrDocumentEntity> CmrDocuments => Set<CmrDocumentEntity>();
    public DbSet<ExpenseCategoryEntity> ExpenseCategories => Set<ExpenseCategoryEntity>();
    public DbSet<TransportExpenseEntity> TransportExpenses => Set<TransportExpenseEntity>();
    public DbSet<CompanySettingsEntity> CompanySettings => Set<CompanySettingsEntity>();
    public DbSet<UserSettingsEntity> UserSettings => Set<UserSettingsEntity>();
    public DbSet<NotificationEntity> Notifications => Set<NotificationEntity>();

    private readonly TimeProvider _clock;
    public DatabaseContext(DbContextOptions<DatabaseContext> options, TimeProvider clock) : base(options)
    {
        _clock = clock;
    }
}
