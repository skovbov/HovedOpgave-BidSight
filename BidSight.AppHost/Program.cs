
var builder = DistributedApplication.CreateBuilder(args);

var postgresPassword = builder.AddParameter("Password");
var userName = builder.AddParameter("Username");


var postgres = builder.AddPostgres("BidSightDb")
    .WithHostPort(5432)
    .WithPassword(postgresPassword)
    .WithUserName(userName);

 var readModel = postgres.AddDatabase("BidSightReadModel");
 var eventJournal = postgres.AddDatabase("bidsight_eventstore");

 var api = builder.AddProject<Projects.BidSight_Api>("api")
     .WithReference(readModel);

 builder.AddProject<Projects.BidSight_Web>("web")
     .WithReference(api)
     .WaitFor(api);

builder.Build().Run();