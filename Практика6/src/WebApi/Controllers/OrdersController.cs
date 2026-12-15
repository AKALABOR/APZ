using Application.Orders.CreateOrder;
using Application.Orders.Dto;
using Application.Orders.Queries;
using Application.Orders.UpdateOrder;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly CreateOrderHandler _createHandler;
    private readonly UpdateOrderHandler _updateHandler;
    private readonly OrderQueryService _queryService;

    public OrdersController(
        CreateOrderHandler createHandler,
        UpdateOrderHandler updateHandler,
        OrderQueryService queryService)
    {
        _createHandler = createHandler;
        _updateHandler = updateHandler;
        _queryService = queryService;
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderCommand command, CancellationToken ct)
    {
        var result = await _createHandler.HandleAsync(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderDto>> GetById(Guid id, CancellationToken ct)
    {
        var dto = await _queryService.GetByIdAsync(id, ct);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPut("{id:guid}/total")]
    public async Task<ActionResult<OrderDto>> UpdateTotal(Guid id, [FromBody] decimal newTotal, CancellationToken ct)
    {
        var updated = await _updateHandler.HandleAsync(new UpdateOrderTotalCommand(id, newTotal), ct);
        return updated is null ? NotFound() : Ok(updated);
    }
}
