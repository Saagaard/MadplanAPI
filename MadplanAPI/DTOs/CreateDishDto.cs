namespace MadplanAPI.DTOs;

/// <summary>
/// Contains the dish data required when creating a new dish.
/// </summary>
public class CreateDishDto
{
    public string Name { get; set; } = null!;
    public string[] Ingredients { get; set; } = [];
    public int Meals { get; set; }
    public bool Vegan { get; set; }
    public string Recipe { get; set; } = null!;
}