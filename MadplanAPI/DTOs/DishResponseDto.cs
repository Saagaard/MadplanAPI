namespace MadplanAPI.DTOs;

public class DishResponseDto
{
    public string? Id { get; set; }
    public string Name { get; set; } = null!;
    public string[] Ingredients { get; set; } = [];
    public int Meals { get; set; }
    public bool Vegan { get; set; }
    public string Recipe { get; set; } = null!;
}