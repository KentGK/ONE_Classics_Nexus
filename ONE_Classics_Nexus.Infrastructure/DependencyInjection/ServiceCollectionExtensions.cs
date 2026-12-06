using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ONE_Classics_Nexus.Application.Abstractions.Repositories;
using ONE_Classics_Nexus.Application.UseCases.Clients;
using ONE_Classics_Nexus.Application.UseCases.Appraisals;
using ONE_Classics_Nexus.Application.UseCases.Inspections;
using ONE_Classics_Nexus.Application.UseCases.Vehicles;
using ONE_Classics_Nexus.Application.Abstractions.Services;
using ONE_Classics_Nexus.Application.Services;
using ONE_Classics_Nexus.Infrastructure.Database;
using ONE_Classics_Nexus.Infrastructure.Numbering;
using ONE_Classics_Nexus.Infrastructure.Repositories.Client;

namespace ONE_Classics_Nexus.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddNexusInfrastructure(this IServiceCollection services)
    {
        // Register both factory types so existing repositories continue to resolve.
        services.AddSingleton<MySqlConnectionFactory>();
        services.AddSingleton<IDbConnectionFactory>(provider => provider.GetRequiredService<MySqlConnectionFactory>());
        services.AddSingleton<MariaDbConnectionFactory>();
        services.TryAddScoped<IAutoNumberGenerator, AutoNumberGenerator>();

        services.AddScoped<IVehicleRepository, ONE_Classics_Nexus.Infrastructure.Repositories.Vehicle.VehicleRepository>();
        services.AddScoped<IVehicleTypeRepository, ONE_Classics_Nexus.Infrastructure.Repositories.Vehicle.VehicleTypeRepository>();
        services.AddScoped<IVehicleService, VehicleService>();
        services.AddScoped<IAppraisalRepository, ONE_Classics_Nexus.Infrastructure.Repositories.Appraisal.AppraisalRepository>();
        services.AddInspectionRepositories();
        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<IAutoNumberGenerator, AutoNumberGenerator>();

        services.AddScoped<ListClientsHandler>();
        services.AddScoped<CreateVehicleHandler>();
        services.AddScoped<SearchVehiclesHandler>();
        services.AddScoped<ArchiveVehicleHandler>();
        services.AddScoped<MergeVehicleHandler>();
        services.AddScoped<GetVehicleHistoryHandler>();
        services.AddScoped<CreateAppraisalHandler>();
        services.AddScoped<CreateInspectionHandler>();
        services.AddScoped<SaveInspectionHandler>();

        return services;
    }
}
