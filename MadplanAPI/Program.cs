using MadplanAPI.DTOs;
using MadplanApi.Models;
using MadplanApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MadplanDbSettings>(
    builder.Configuration.GetSection("MadplanDB"));

builder.Services.AddSingleton<DishService>();

builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = null;
});

builder.Services.AddOpenApi();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", app.Environment.ApplicationName);
    });
}

var dishesGroup = app.MapGroup("/dishes");

dishesGroup.MapGet("/random", async (
    DishService service,
    bool? vegan,
    int? meals,
    int count = 5) => 
    {
    if (count < 1)
    {
        return Results.BadRequest("Count must be at least 1.");
    }

    var dishes = await service.GetRandomAsync(vegan, meals, count);

    var response = dishes.Select(dish => new DishResponseDto
    {
        Id = dish.Id,
        Name = dish.Name,
        Ingredients = dish.Ingredients,
        Meals = dish.Meals,
        Vegan = dish.Vegan,
        Recipe = dish.Recipe
    });

    return Results.Ok(response);
});

dishesGroup.MapGet("/", async (DishService service) =>
{
    var dishes = await service.GetAsync();

    var response = dishes.Select(dish => new DishResponseDto
    {
        Id = dish.Id,
        Name = dish.Name,
        Ingredients = dish.Ingredients,
        Meals = dish.Meals,
        Vegan = dish.Vegan,
        Recipe = dish.Recipe
    });

    return Results.Ok(response);
});

dishesGroup.MapGet("/{id:length(24)}", async (string id, DishService service) =>
{
    var dish = await service.GetAsync(id);

    if (dish is null)
    {
        return Results.NotFound();
    }

    var response = new DishResponseDto
    {
        Id = dish.Id,
        Name = dish.Name,
        Ingredients = dish.Ingredients,
        Meals = dish.Meals,
        Vegan = dish.Vegan,
        Recipe = dish.Recipe
    };

    return Results.Ok(response);
});

dishesGroup.MapPost("/", async (CreateDishDto dto, DishService service) =>
{
    var dish = new Dish
    {
        Name = dto.Name,
        Ingredients = dto.Ingredients,
        Meals = dto.Meals,
        Vegan = dto.Vegan,
        Recipe = dto.Recipe
    };

    await service.CreateAsync(dish);

    var response = new DishResponseDto
    {
        Id = dish.Id,
        Name = dish.Name,
        Ingredients = dish.Ingredients,
        Meals = dish.Meals,
        Vegan = dish.Vegan,
        Recipe = dish.Recipe
    };

    return Results.Created($"/dishes/{dish.Id}", response);
});

dishesGroup.MapPut("/{id:length(24)}", async (
    string id,
    UpdateDishDto dto,
    DishService service) =>
{
    var existingDish = await service.GetAsync(id);

    if (existingDish is null)
    {
        return Results.NotFound();
    }

    var updatedDish = new Dish
    {
        Id = existingDish.Id,
        Name = dto.Name,
        Ingredients = dto.Ingredients,
        Meals = dto.Meals,
        Vegan = dto.Vegan,
        Recipe = dto.Recipe
    };

    await service.UpdateAsync(id, updatedDish);

    return Results.NoContent();
});

dishesGroup.MapDelete("/{id:length(24)}", async (string id, DishService service) =>
{
    var dish = await service.GetAsync(id);

    if (dish is null)
    {
        return Results.NotFound();
    }

    await service.RemoveAsync(id);

    return Results.NoContent();
});

app.UseHttpsRedirection();

app.Run();