
var builder = DistributedApplication.CreateBuilder(args);


var postgres = builder.AddPostgres("BidSightDb")
    .WithHostPort(5432)
    .WithEnvironment("POSTGRES_USER", builder.Configuration["Postgres:Username"])
    .WithEnvironment("POSTGRES_PASSWORD", builder.Configuration["Postgres:Password"]);

 var readModel = postgres.AddDatabase("BidSightReadModel") ;
 var eventStore = postgres.AddDatabase("BidSightEventStore");

 var api = builder.AddProject<Projects.BidSight_Api>("api")
     .WithReference(readModel)
     .WithReference(eventStore)
     .WaitFor(eventStore);

 builder.AddProject<Projects.BidSight_Web>("web")
     .WithReference(api)
     .WaitFor(api);

builder.Build().Run();