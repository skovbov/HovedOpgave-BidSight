using Akka.Actor;
using Akka.Hosting;
using Akka.Persistence.Sql.Config;
using Akka.Persistence.Sql.Hosting;
using BidSight.Application.Actors;
using BidSight.Infrastructure;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddAkka("ActorSystem", configurationBuilder =>
{
    configurationBuilder
        .ConfigureLoggers(setup =>
        {
            setup.LogLevel = Akka.Event.LogLevel.DebugLevel; 
            setup.AddLoggerFactory(); 
        })
        .WithSqlPersistence(
            connectionString: builder.Configuration.GetConnectionString("BidSightEventStore"),
            providerName: LinqToDB.ProviderName.PostgreSQL,
            autoInitialize: true,
            tagStorageMode: TagMode.Both
            )
        .WithActors((system, registry) =>
        {
            // Tilføj actors her
            system.ActorOf(Props.Create(() => new TestActor()), "test");
        });
});

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();