using Microsoft.AspNetCore.Mvc;
using SalesOrder.Api.Data;
using SalesOrder.Api.Errors;
using SalesOrder.Contracts.Models;

namespace SalesOrder.Api.Controllers;

[ApiController]
[Route("api/sales-orders")]
public sealed class SalesOrdersController(ISalesOrderRepository repository) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SalesOrderDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SalesOrderDto>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] DateOnly? orderDate,
        CancellationToken cancellationToken)
    {
        if (search?.Length > 100)
        {
            return BadRequest("Search text must be 100 characters or fewer.");
        }

        var orders = await repository.GetAllAsync(search, orderDate, cancellationToken);
        return Ok(orders);
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(SalesOrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SalesOrderDto>> GetById(long id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest("The sales-order ID must be greater than zero.");
        }

        var order = await repository.GetByIdAsync(id, cancellationToken);
        if (order is null)
        {
            return NotFound();
        }

        return Ok(order);
    }

    [HttpPost]
    [ProducesResponseType(typeof(SalesOrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SalesOrderDto>> Create(
        [FromBody] UpsertSalesOrderRequest request,
        CancellationToken cancellationToken)
    {
        var id = await repository.CreateAsync(request, cancellationToken);
        var created = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("The created sales order could not be reloaded.");
        return CreatedAtAction(nameof(GetById), new { id }, created);
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        long id,
        [FromBody] UpsertSalesOrderRequest request,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest("The sales-order ID must be greater than zero.");
        }

        await repository.UpdateAsync(id, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest("The sales-order ID must be greater than zero.");
        }

        await repository.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
