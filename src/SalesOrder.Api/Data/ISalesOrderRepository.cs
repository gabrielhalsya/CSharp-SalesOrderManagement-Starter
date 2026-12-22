using SalesOrder.Contracts.Models;

namespace SalesOrder.Api.Data;

public interface ISalesOrderRepository
{
    Task<IReadOnlyList<SalesOrderDto>> GetAllAsync(
        string? search,
        DateOnly? orderDate,
        CancellationToken cancellationToken);

    Task<SalesOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken);

    Task<IReadOnlyList<CustomerDto>> GetCustomersAsync(CancellationToken cancellationToken);

    Task<long> CreateAsync(UpsertSalesOrderRequest request, CancellationToken cancellationToken);

    Task UpdateAsync(long id, UpsertSalesOrderRequest request, CancellationToken cancellationToken);

    Task DeleteAsync(long id, CancellationToken cancellationToken);
}
