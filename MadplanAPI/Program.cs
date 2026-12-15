using MadplanAPI.DTOs;
using MadplanApi.Models;
using MadplanApi.Services;

// Creates the web application and loads configuration from appsettings and environment variables
var builder = WebApplication.CreateBuilder(args);

// Loads MongoDB connection settings from the "MadplanDB" configuration section
builder.Services.Configure<MadplanDbSettings>(
    builder.Configuration.GetSection("MadplanDB"));

// Registers the dish service so it can be injected into API endpoints
builder.Services.AddSingleton<DishService>();

// Preserves property names exactly as declared when serializing JSON responses
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = null;
});

// Registers API documentation support
builder.Services.AddOpenApi();
var app = builder.Build();

// Enables API documentation only while the application is running in development mode
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        // Points Swagger UI to the generated OpenAPI specification
        options.SwaggerEndpoint("/openapi/v1.json", app.Environment.ApplicationName);
    });
}

// Defines the shared route prefix for all dish endpoints
var dishesGroup = app.MapGroup("/dishes");

// GET /dishes/random: returns a random selection of dishes, optionally filtered by vegan status and meals
dishesGroup.MapGet("/random", async (
    DishService service,
    bool? vegan,
    int? meals,
    int count = 5) => 
    {
    // Reject requests that ask for fewer than one dish
    if (count < 1)
    {
        return Results.BadRequest("Count must be at least 1.");
    }

    // Retrieves matching random dishes from the database
    var dishes = await service.GetRandomAsync(vegan, meals, count);

    // Converts database models to response DTOs before returning them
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

// GET /dishes: returns all dishes
dishesGroup.MapGet("/", async (DishService service) =>
{
    var dishes = await service.GetAsync();

    // Converts database models to response DTOs before returning them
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

// GET /dishes/{id}: returns one dish by MongoDB ObjectId
dishesGroup.MapGet("/{id:length(24)}", async (string id, DishService service) =>
{
    var dish = await service.GetAsync(id);

    // Returns 404 when no dish exists for the supplied id
    if (dish is null)
    {
        return Results.NotFound();
    }

    // Converts the database model to a response DTO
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

// POST "/dishes" - creates a dish from the submitted request data
dishesGroup.MapPost("/", async (CreateDishDto dto, DishService service) =>
{
    // Maps request fields to a MongoDB dish model
    var dish = new Dish
    {
        Name = dto.Name,
        Ingredients = dto.Ingredients,
        Meals = dto.Meals,
        Vegan = dto.Vegan,
        Recipe = dto.Recipe
    };

    await service.CreateAsync(dish);

    // Returns the created dish including the id assigned by MongoDB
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

// PUT "/dishes/{id}" replaces an existing dish with the submitted data
dishesGroup.MapPut("/{id:length(24)}", async (
    string id,
    UpdateDishDto dto,
    DishService service) =>
{
    var existingDish = await service.GetAsync(id);

    // Returns 404 when the dish to update does not exist.
    if (existingDish is null)
    {
        return Results.NotFound();
    }

    // Keeps the existing id while applying all fields from the update request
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

    // Returns 204
    return Results.NoContent();
});

// DELETE "/dishes/{id}" removes a dish from the database
dishesGroup.MapDelete("/{id:length(24)}", async (string id, DishService service) =>
{
    var dish = await service.GetAsync(id);

    // Returns 404 when the dish to delete does not exist
    if (dish is null)
    {
        return Results.NotFound();
    }

    await service.RemoveAsync(id);

    // Returns 204 to indicate that the deletion succeeded without a response body
    return Results.NoContent();
});

// Redirects HTTP requests to HTTPS
app.UseHttpsRedirection();

// Starts the web application and begins listening for requests
app.Run();