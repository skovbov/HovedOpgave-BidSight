
var builder = DistributedApplication.CreateBuilder(args);

var postgresPassword = builder.AddParameter("Password");
var userName = builder.AddParameter("Username");

var postgres = builder.AddPostgres("BidSightDb")
    .WithHostPort(5432)
    .WithPassword(postgresPassword)
    .WithUserName(userName);

var kafka = builder.AddKafka("kafka")
    .WithKafkaUI();

var minio = builder.AddMinioContainer("minio")
    .WithHostPort(10292)
    .WithDataVolume();

 var readModel = postgres.AddDatabase("bidsightreadmodel");
 var eventJournal = postgres.AddDatabase("bidsighteventstore");

 var api = builder.AddProject<Projects.BidSight_Api>("api")
     .WithReference(readModel)
     .WithReference(eventJournal)
     .WithReference(kafka)
     .WithReference(minio)
     .WaitFor(kafka)
     .WaitFor(minio)
     .WaitFor(eventJournal);

 builder.AddProject<Projects.BidSight_Web>("web")
     .WithReference(api)
     .WaitFor(api);

builder.Build().Run();