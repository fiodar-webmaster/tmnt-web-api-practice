using Microsoft.AspNetCore.Mvc;
using tmnt_web_api_practice.DTOs;

namespace tmnt_web_api_practice.Services;

public interface IOrderService
{
    Task<TurtleOrdersDto> GetOrdersAsync(int IdTurtle);
    
    Task<int> CreateOrdersAsync(int IdTurtle, CreateOrderDto request);
    
}