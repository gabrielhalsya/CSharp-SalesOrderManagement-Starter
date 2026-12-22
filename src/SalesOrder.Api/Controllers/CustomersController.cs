using Microsoft.AspNetCore.Mvc;
using SalesOrder.Api.Data;
using SalesOrder.Contracts.Models;

namespace SalesOrder.Api.Controllers;

[ApiController]
[Route("api/customers")]
public sealed class CustomersController(ISalesOrderRepository repository) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CustomerDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetAll(CancellationToken cancellationToken)
    {
        var customers = await repository.GetCustomersAsync(cancellationToken);
        return Ok(customers);
    }
}
