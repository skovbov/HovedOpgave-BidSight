using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

 var postgres = builder.AddPostgres("BidSightDb");

 var readModel = postgres.AddDatabase("BidSightReadModel");
 var eventStore = postgres.AddDatabase("BidSightEventStore");

 var api = builder.AddProject<Projects.BidSight_Api>("api")
     .WithReference(readModel)
     .WithReference(eventStore)
     .WaitFor(eventStore);

 builder.AddProject<Projects.BidSight_Web>("web")
     .WithReference(api)
     .WaitFor(api);

builder.Build().Run();