using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ReservationService.Application.Abstractions;
using ReservationService.Application.Services;
using ReservationService.Domain.Repositories;
using ReservationService.Infrastructure.Kafka;
using ReservationService.Infrastructure.Persistence;
using ReservationService.Infrastructure.Repositories;

namespace ReservationService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ReservationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("ReservationDb")));

        services.Configure<KafkaOptions>(configuration.GetSection(KafkaOptions.SectionName));

        services.AddScoped<ISpaceRepository, SpaceRepository>();
        services.AddScoped<IHookahRepository, HookahRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();

        services.AddSingleton<IEventPublisher, KafkaEventPublisher>();

        services.AddScoped<ISpaceService, SpaceServiceImpl>();
        services.AddScoped<IHookahService, HookahServiceImpl>();
        services.AddScoped<IReservationService, ReservationServiceImpl>();

        return services;
    }
}
