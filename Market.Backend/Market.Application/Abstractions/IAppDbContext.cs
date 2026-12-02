using Market.Domain.Entities.Documents;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Notifications;
using Market.Domain.Entities.Settings;
using Market.Domain.Entities.Transport;

namespace Market.Application.Abstractions;

// Application layer
public interface IAppDbContext
{
    DbSet<MarketUserEntity> Users { get; }
    DbSet<RefreshTokenEntity> RefreshTokens { get; }
    DbSet<PasswordResetTokenEntity> PasswordResetTokens { get; }

    DbSet<CurrencyEntity> Currencies { get; }
    DbSet<ExchangeRateEntity> ExchangeRates { get; }

    DbSet<ClientEntity> Clients { get; }
    DbSet<DriverEntity> Drivers { get; }
    DbSet<VehicleEntity> Vehicles { get; }
    DbSet<TransportOrderEntity> TransportOrders { get; }
    DbSet<TransportStatusHistoryEntity> TransportStatusHistories { get; }
    DbSet<TransportAssignmentHistoryEntity> TransportAssignmentHistories { get; }
    DbSet<CmrDocumentEntity> CmrDocuments { get; }
    DbSet<ExpenseCategoryEntity> ExpenseCategories { get; }
    DbSet<TransportExpenseEntity> TransportExpenses { get; }
    DbSet<CompanySettingsEntity> CompanySettings { get; }
    DbSet<UserSettingsEntity> UserSettings { get; }
    DbSet<NotificationEntity> Notifications { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}
