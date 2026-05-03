namespace tmnt_web_api_practice.DTOs;

public class CreateOrderDto
{
    public DateTime OrderDate { get; set; }
    public string? Notes { get; set; }
    public List<PizzaDto> Pizzas { get; set; }
}