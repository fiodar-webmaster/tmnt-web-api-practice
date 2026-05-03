namespace tmnt_web_api_practice.DTOs;

public class OrderDetailsDto
{
    public int IdOrder { get; set; }
    public DateTime OrderDate { get; set; }
    public string Notes { get; set; } = string.Empty;
    public List<PizzaDto> Pizzas { get; set; }
    
}