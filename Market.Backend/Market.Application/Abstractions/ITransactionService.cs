namespace Market.Application.Abstractions;

public interface ITransactionService
{
    Task ExecuteSerializableAsync(
        Func<CancellationToken, Task> operation,
        CancellationToken ct);
}