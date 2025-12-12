using BidSight.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;

var builder = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

IConfigurationRoot configuration = builder.Build();

var host = configuration["Postgres:Host"];
var port = configuration["Postgres:Port"];
var username = configuration["Postgres:Username"];
var password = configuration["Postgres:Password"];
var database = configuration["Postgres:Database"];
var readDatabase = configuration["Postgres:ReadDatabase"];

var masterConnectionString = $"Host={host};Port={port};Username={username};Password={password}";
var readmodelDbConnectionString = $"Host={host};Port={port};Database={readDatabase};Username={username};Password={password}";

try
{
    Console.WriteLine($"Checking if database '{database}' exists...");

    await using var connection = new NpgsqlConnection(masterConnectionString);
    await connection.OpenAsync();
    
    await using var checkCmd = new NpgsqlCommand(
        "SELECT 1 FROM pg_database WHERE datname = @dbname",
        connection);
    checkCmd.Parameters.AddWithValue("dbname", database);

    var exists = await checkCmd.ExecuteScalarAsync() != null;

    if (exists)
    {
        Console.WriteLine($"Database '{database}' already exists");
    }
    else
    {
        Console.WriteLine($"Creating database '{database}'...");
        
        await using var createCmd = new NpgsqlCommand($"CREATE DATABASE {database}", connection);
        await createCmd.ExecuteNonQueryAsync();
        
        Console.WriteLine($"Database '{database}' created successfully!");
    }
    
    Console.WriteLine("🔄 Running migrations...");

    var optionsBuilder = new DbContextOptionsBuilder<ReadModelDbContext>();
    optionsBuilder.UseNpgsql(readmodelDbConnectionString);

    await using var dbContext = new ReadModelDbContext(optionsBuilder.Options);
    await dbContext.Database.MigrateAsync();

    Console.WriteLine("Migrations completed");
    return 0;
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
    return 1;
}