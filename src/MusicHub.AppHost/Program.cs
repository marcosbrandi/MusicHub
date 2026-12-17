var builder = DistributedApplication.CreateBuilder(args);
var postgres = builder.AddPostgres("postgres").WithDataVolume();
var database = postgres.AddDatabase("musichub");
builder.AddDotnetProject("api", "../MusicHub.Api/MusicHub.Api.csproj").WithReference(database).WaitFor(database);
builder.AddDotnetProject("web", "../MusicHub.Web/MusicHub.Web.csproj").WithReference(database).WaitFor(database);
builder.Build().Run();
