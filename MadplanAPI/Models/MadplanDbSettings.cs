namespace MadplanApi.Models;

/// <summary>
/// Contains the MongoDB connection and collection settings for the application.
/// </summary>
public class MadplanDbSettings
{
    public string ConnectionString { get; set; } = null!;

    public string DatabaseName { get; set; } = null!;

    public string DishCollectionName { get; set; } = null!;
}