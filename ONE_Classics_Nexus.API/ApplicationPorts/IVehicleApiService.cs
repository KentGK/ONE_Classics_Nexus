using ONE_Classics_Nexus.API.Contracts.Vehicles;

namespace ONE_Classics_Nexus.API.ApplicationPorts;

public interface IVehicleApiService
{
    Task<VehicleResponse> CreateAsync(
        CreateVehicleRequest request,
        CancellationToken cancellationToken);
    Task<VehicleResponse?> GetByIdAsync(
        Guid vehicleId,
        CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(
        Guid vehicleId,
        UpdateVehicleRequest request,
        CancellationToken cancellationToken = default);
}
