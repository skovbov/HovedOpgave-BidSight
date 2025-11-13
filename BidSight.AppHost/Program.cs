var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.BidSight_Api>("api");

builder.AddProject<Projects.BidSight_Web>("web")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();