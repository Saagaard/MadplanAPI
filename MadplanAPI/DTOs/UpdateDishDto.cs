namespace MadplanAPI.DTOs;

/// <summary>
/// Contains the dish data used when updating an existing dish.
/// </summary>
public class UpdateDishDto
{
    public string Name { get; set; } = null!;
    public string[] Ingredients { get; set; } = [];
    public int Meals { get; set; }
    public bool Vegan { get; set; }
    public string Recipe { get; set; } = null!;
}