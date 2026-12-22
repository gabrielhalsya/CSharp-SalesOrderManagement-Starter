using System.ComponentModel.DataAnnotations;
using SalesOrder.Contracts.Models;

namespace SalesOrder.Api.Tests;

public sealed class UpsertSalesOrderRequestTests
{
    [Fact]
    public void Valid_request_passes_validation()
    {
        var request = new UpsertSalesOrderRequest
        {
            OrderNo = "SO-2026-001",
            OrderDate = new DateOnly(2026, 12, 22),
            CustomerId = 1
        };

        var errors = Validate(request);

        Assert.Empty(errors);
    }

    [Fact]
    public void Missing_order_date_is_rejected()
    {
        var request = new UpsertSalesOrderRequest { OrderNo = "SO-2026-002", CustomerId = 1 };

        var errors = Validate(request);

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(UpsertSalesOrderRequest.OrderDate)));
    }

    [Theory]
    [InlineData("", 1)]
    [InlineData("ORDER-NUMBER-THAT-IS-TOO-LONG", 1)]
    [InlineData("SO-2026-001", 0)]
    public void Invalid_request_is_rejected(string orderNo, int customerId)
    {
        var request = new UpsertSalesOrderRequest
        {
            OrderNo = orderNo,
            OrderDate = new DateOnly(2026, 12, 22),
            CustomerId = customerId
        };

        var errors = Validate(request);

        Assert.NotEmpty(errors);
    }

    private static List<ValidationResult> Validate(UpsertSalesOrderRequest request)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(request);
        Validator.TryValidateObject(request, context, results, validateAllProperties: true);
        return results;
    }
}
