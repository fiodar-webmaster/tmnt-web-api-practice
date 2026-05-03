namespace tmnt_web_api_practice.DTOs;

public class TurtleOrdersDto
{
    public string Name { get; set; } = string.Empty;
    public string Weapon { get; set; } = string.Empty;
    public List<OrderDetailsDto> Orders { get; set; } = [];
}