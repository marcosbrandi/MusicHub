using Microsoft.AspNetCore.Authentication;
using MusicHub.Api.Discovery;
using MusicHub.Application.Discovery;
using MusicHub.Infrastructure.Discovery;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddDataProtection();
builder.Services.AddAuthentication(ConsumerAuthenticationDefaults.Scheme)
    .AddScheme<AuthenticationSchemeOptions, ClosedConsumerAuthenticationHandler>(
        ConsumerAuthenticationDefaults.Scheme, _ => { });
builder.Services.AddAuthorization();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));
builder.Services.AddSingleton<IConsumerProviderAccess, DenyAllConsumerProviderAccess>();
builder.Services.AddSingleton<IContinuationTokenProtector, DataProtectionContinuationTokenProtector>();
builder.Services.AddScoped<SearchReleasesHandler>();

var app = builder.Build();
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/health", () => Results.Ok(new { status = "ok" })).WithName("Health");
app.MapReleaseSearchEndpoints();
app.Run();

public partial class Program { }
