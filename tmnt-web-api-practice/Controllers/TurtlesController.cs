using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using tmnt_web_api_practice.DTOs;
using tmnt_web_api_practice.Exceptions;
using tmnt_web_api_practice.Services;

namespace tmnt_web_api_practice.Controllers;

[Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
[ApiController]
public class TurtlesController : ControllerBase
{
    private readonly IOrderService _orderService;
    public TurtlesController(IOrderService orderService)
    {
        _orderService = orderService;
    }
    
    
    [HttpGet("{IdTurtle}/orders")]
    public async Task<IActionResult> GetOrdersAsync(int IdTurtle)
    {
        try
        {
            var result = await _orderService.GetOrdersAsync(IdTurtle);
            return Ok(result);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost("{IdTurtle}/orders")]
    public async Task<IActionResult> CreateOrdersAsync([FromRoute] int IdTurtle, [FromBody] CreateOrderDto request)
    {
        if (!request.Pizzas.Any())
        {
            return BadRequest("Cannot create empty order");
        }

        try
        {
            int newOrderId = await _orderService.CreateOrdersAsync(IdTurtle, request);
            return Created($"/api/Turtles/{IdTurtle}/orders/{newOrderId}", null);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (NavigationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}