using Microsoft.AspNetCore.Authentication;
using MusicHub.Api.Discovery;
using MusicHub.Api.Providers;
using MusicHub.Application.Discovery;
using MusicHub.Application.Providers;
using MusicHub.Infrastructure.Discovery;
using MusicHub.Infrastructure.Providers;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddDataProtection();
builder.Services.AddAuthentication(ConsumerAuthenticationDefaults.Scheme)
    .AddScheme<AuthenticationSchemeOptions, ClosedConsumerAuthenticationHandler>(
        ConsumerAuthenticationDefaults.Scheme, _ => { });
builder.Services.AddAuthorization();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));
builder.Services.AddOptions<ProviderRegistryOptions>()
    .Bind(builder.Configuration.GetSection(ProviderRegistryOptions.SectionName))
    .Validate(ProviderRegistryOptionsValidator.IsValid,
        "Provider registry configuration contains duplicate keys, invalid capabilities, invalid URLs or inconsistent grants.")
    .ValidateOnStart();
builder.Services.AddSingleton<ConfiguredProviderRegistry>();
builder.Services.AddSingleton<IConsumerProviderAccess>(services =>
    services.GetRequiredService<ConfiguredProviderRegistry>());
builder.Services.AddSingleton<IProviderRegistry>(services =>
    services.GetRequiredService<ConfiguredProviderRegistry>());
builder.Services.AddSingleton<IContinuationTokenProtector, DataProtectionContinuationTokenProtector>();
builder.Services.AddScoped<SearchReleasesHandler>();

var app = builder.Build();
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/health", () => Results.Ok(new { status = "ok" })).WithName("Health");
app.MapReleaseSearchEndpoints();
app.MapProviderCatalogEndpoints();
app.Run();

public partial class Program { }
