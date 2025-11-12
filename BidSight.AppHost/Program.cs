using Google.Protobuf.WellKnownTypes;

var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.BidSight_Presentation>("api");

builder.AddProject<Projects.BidSight_Web>("web")
    .WithReference(api);

builder.Build().Run();
