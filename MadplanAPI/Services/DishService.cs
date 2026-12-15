using MadplanApi.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace MadplanApi.Services;

/// <summary>
/// Provides database operations for dishes stored in MongoDB.
/// </summary>
public class DishService(IOptions<MadplanDbSettings> MadplanDbSettings)
{
    private readonly IMongoCollection<Dish> _dishesCollection = new MongoClient(MadplanDbSettings.Value.ConnectionString)
        .GetDatabase(MadplanDbSettings.Value.DatabaseName)
        .GetCollection<Dish>(MadplanDbSettings.Value.DishCollectionName);

    // Gets all dishes
    public async Task<List<Dish>> GetAsync() =>
        await _dishesCollection.Find(_ => true).ToListAsync();

    // Gets a specific dish with an id
    public async Task<Dish?> GetAsync(string id) =>
        await _dishesCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
    
    // Get random dishes depending on different criteria
    public async Task<List<Dish>> GetRandomAsync(bool? vegan, int? meals, int count)
    {
        // Get all dishes
        var dishes = await GetAsync();

        // New list filtered with the entered criteria (LINQ)
        var matchingDishes = dishes
            .Where(dish => vegan is null || dish.Vegan == vegan)
            .Where(dish => meals is null || dish.Meals == meals);

        // Shuffles the dishes randomly, takes the amount of dishes requested, and puts it into a list and returns it
        return matchingDishes
            .OrderBy(dish => Random.Shared.Next())
            .Take(count)
            .ToList();
    }

    // Creates a new dish
    public async Task CreateAsync(Dish newDish) =>
        await _dishesCollection.InsertOneAsync(newDish);

    // Updates an existing dish with an id
    public async Task UpdateAsync(string id, Dish updatedDish) =>
        await _dishesCollection.ReplaceOneAsync(x => x.Id == id, updatedDish);

    // Removes an existing dish with an id
    public async Task RemoveAsync(string id) =>
        await _dishesCollection.DeleteOneAsync(x => x.Id == id);
}