using DemoApp.Endpoints;
using DemoApp.Services;

LoadEnv();

var builder = WebApplication.CreateBuilder(args);
var databaseUrl = builder.Configuration["DATABASE_URL"]
    ?? throw new InvalidOperationException("DATABASE_URL is not set");
var port = builder.Configuration["PORT"] ?? "9900";

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

//passing factory method to service provider
builder.Services.AddSingleton<IUserService>(sp => new PostgresUserService(databaseUrl));

var app = builder.Build();
app.UseCors();

try
{
    await app.Services.GetRequiredService<IUserService>().InitDbAsync();
}
catch(Exception ex)
{
    Console.Error.WriteLine($"Failed to connect to DB: {ex.Message}");
    return;
}

app.MapGet("/api/users", Users.GetAll);
app.MapPost("/api/users", Users.Create);
app.MapPut("/api/users/{userid:int}", Users.Update);
app.MapDelete("/api/users/{userid:int}", Users.Delete);

Console.WriteLine($"Server running on http://localhost:{port}");
app.Run($"http://0.0.0.0:{port}");

static void LoadEnv(string filePath = ".env")
{
    if(!File.Exists(filePath)) return;
    foreach(var rawLine in File.ReadAllLines(filePath))
    {
        var line = rawLine.Trim();
        if(line.Length == 0 || line.StartsWith('#')) continue;
        var idx = line.IndexOf('=');
        if(idx <= 0) continue;
        var key = line[..idx].Trim();
        var value = line[(idx + 1)..].Trim().Trim('"').Trim('\'');
        if(string.IsNullOrEmpty(Environment.GetEnvironmentVariable(key)))
            Environment.SetEnvironmentVariable(key, value);
    }
}
