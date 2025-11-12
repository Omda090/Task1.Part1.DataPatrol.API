using DataPatrol.API.Features.NumberServices;
using Microsoft.AspNetCore.Http.Json;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Keep property names as declared (PascalCase) to match the required JSON.
builder.Services.Configure<JsonOptions>(o =>
{
    o.SerializerOptions.PropertyNamingPolicy = null; // System.Text.Json
});

// DI: register our provider (Strategy-style abstraction)
builder.Services.AddSingleton<IRandomNumberProvider, RandomNumberProvider>();




builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


// GET /api/random  ->  { "Data": { "Number": <n> } }
app.MapGet("/api/random", (IRandomNumberProvider rng) =>
{
    var value = rng.Next(0, 9);               // choose any range you prefer
    var body = new ApiResponse<NumberDto>(new NumberDto(value));

    // Ensure the same serialization options if this route is ever called outside MVC pipeline.
    return Results.Json(body, new JsonSerializerOptions { PropertyNamingPolicy = null });
});


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
