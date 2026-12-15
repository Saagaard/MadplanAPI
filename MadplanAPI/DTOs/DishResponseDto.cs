namespace MadplanAPI.DTOs;

/// <summary>
/// Represents the dish data returned by the API.
/// </summary>
public class DishResponseDto
{
    public string? Id { get; set; }
    public string Name { get; set; } = null!;
    public string[] Ingredients { get; set; } = [];
    public int Meals { get; set; }
    public bool Vegan { get; set; }
    public string Recipe { get; set; } = null!;
}