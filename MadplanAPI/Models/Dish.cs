using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MadplanApi.Models;

/// <summary>
/// Represents a dish and is stored as a document in MongoDB.
/// </summary>
public class Dish
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("name")]
    public string Name { get; set; } = null!;

    [BsonElement("ingredients")]
    public string[] Ingredients { get; set; } = [];

    [BsonElement("meals")]
    public int Meals { get; set; } = 0;

    [BsonElement("vegan")]
    public bool Vegan { get; set; } = false;

    [BsonElement("recipe")]
    public string Recipe { get; set; } = null!;
}