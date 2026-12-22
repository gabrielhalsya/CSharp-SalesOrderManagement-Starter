namespace SalesOrder.Contracts.Models;

public sealed record SalesOrderDto(
    long Id,
    string OrderNo,
    DateOnly OrderDate,
    int CustomerId,
    string CustomerName);
