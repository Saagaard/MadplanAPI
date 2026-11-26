using MadplanApi.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace MadplanApi.Services;

public class DishService(IOptions<MadplanDbSettings> MadplanDbSettings)
{
    private readonly IMongoCollection<Dish> _dishesCollection = new MongoClient(MadplanDbSettings.Value.ConnectionString)
        .GetDatabase(MadplanDbSettings.Value.DatabaseName)
        .GetCollection<Dish>(MadplanDbSettings.Value.DishCollectionName);

    public async Task<List<Dish>> GetAsync() =>
        await _dishesCollection.Find(_ => true).ToListAsync();

    public async Task<List<Dish>> GetRandomAsync(bool? vegan, int? meals, int count)
    {
        var dishes = await GetAsync();

        var matchingDishes = dishes
            .Where(dish => vegan is null || dish.Vegan == vegan)
            .Where(dish => meals is null || dish.Meals == meals);

        return matchingDishes
            .OrderBy(dish => Random.Shared.Next())
            .Take(count)
            .ToList();
    }

    public async Task<Dish?> GetAsync(string id) =>
        await _dishesCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Dish newDish) =>
        await _dishesCollection.InsertOneAsync(newDish);

    public async Task UpdateAsync(string id, Dish updatedDish) =>
        await _dishesCollection.ReplaceOneAsync(x => x.Id == id, updatedDish);

    public async Task RemoveAsync(string id) =>
        await _dishesCollection.DeleteOneAsync(x => x.Id == id);
}