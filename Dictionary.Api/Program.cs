using Dictionary.Api.Data;
using Dictionary.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddOpenApi();

// Add DbContext
builder.Services.AddDbContext<DictionaryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add HttpClient for external API calls
builder.Services.AddHttpClient<DictionaryService>();

// Add DictionaryService
builder.Services.AddScoped<DictionaryService>();

var app = builder.Build();

// Auto-migrate database on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DictionaryDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    // Wait for SQL Server to be ready (important for Docker)
    var maxRetries = 10;
    var delay = TimeSpan.FromSeconds(5);
    
    for (int i = 0; i < maxRetries; i++)
    {
        try
        {
            logger.LogInformation("Attempting to connect to database (attempt {Attempt}/{MaxRetries})", i + 1, maxRetries);
            db.Database.Migrate();
            logger.LogInformation("Database migration completed successfully");
            break;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Database connection failed, retrying in {Delay} seconds...", delay.TotalSeconds);
            if (i == maxRetries - 1)
            {
                logger.LogError("Could not connect to database after {MaxRetries} attempts", maxRetries);
                throw;
            }
            Thread.Sleep(delay);
        }
    }
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// GET /api/words - Get all cached words
app.MapGet("/api/words", async (DictionaryService service) =>
{
    var words = await service.GetAllCachedWordsAsync();
    return Results.Ok(words);
})
.WithName("GetAllWords")
.WithOpenApi();

// GET /api/words/{word} - Lookup a word
app.MapGet("/api/words/{word}", async (string word, DictionaryService service) =>
{
    if (string.IsNullOrWhiteSpace(word))
    {
        return Results.BadRequest(new { error = "Word cannot be empty" });
    }

    var result = await service.GetWordAsync(word);
    
    if (result == null)
    {
        return Results.NotFound(new { error = "Word not found" });
    }

    return Results.Ok(result);
})
.WithName("GetWord")
.WithOpenApi();

app.Run();