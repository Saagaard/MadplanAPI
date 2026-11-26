namespace MadplanApi.Models;

public class MadplanDbSettings
{
    public string ConnectionString { get; set; } = null!;

    public string DatabaseName { get; set; } = null!;

    public string DishCollectionName { get; set; } = null!;
}