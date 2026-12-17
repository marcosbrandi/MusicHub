using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MusicHub.Infrastructure.Persistence;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMusicHubPersistence(
        this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        services.AddDbContext<MusicHubDbContext>(options => options.UseNpgsql(connectionString));
        return services;
    }
}
