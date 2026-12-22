using System.ComponentModel.DataAnnotations;

namespace SalesOrder.Contracts.Models;

public sealed class UpsertSalesOrderRequest
{
    [Required]
    [StringLength(20, MinimumLength = 1)]
    public string OrderNo { get; init; } = string.Empty;

    [Required]
    public DateOnly? OrderDate { get; init; }

    [Range(1, int.MaxValue)]
    public int CustomerId { get; init; }
}
