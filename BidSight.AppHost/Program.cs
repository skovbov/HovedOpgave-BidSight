var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.BidSight_Web>("web");

builder.Build().Run();