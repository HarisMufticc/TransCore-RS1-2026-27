namespace Market.Application.Modules.TransportExpenses.Queries.List;

public sealed class ListTransportExpensesQuery : IRequest<ListTransportExpensesResponse>
{
    [JsonIgnore]
    public int TransportOrderId { get; set; }
    public int? ExpenseCategoryId { get; init; }
    public DateOnly? DateFrom { get; init; }
    public DateOnly? DateTo { get; init; }

    // Validate raw values before PageRequest normalizes them.
    public ExpensePaging Paging { get; init; } = new();

    public sealed class ExpensePaging
    {
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = PageRequest.DefaultPageSize;
    }
}
