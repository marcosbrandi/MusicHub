var builder = DistributedApplication.CreateBuilder(args);
var postgres = builder.AddPostgres("postgres").WithDataVolume();
var database = postgres.AddDatabase("musichub");
builder.AddProject<Projects.MusicHub_Api>("api").WithReference(database).WaitFor(database);
builder.AddProject<Projects.MusicHub_Web>("web").WithReference(database).WaitFor(database);
builder.Build().Run();
