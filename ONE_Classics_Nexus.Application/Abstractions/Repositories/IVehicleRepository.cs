using ONE_Classics_Nexus.Domain.Entities;

namespace ONE_Classics_Nexus.Application.Abstractions.Repositories
{
    public interface IVehicleRepository
    {
        Task<Vehicle?> InsertAsync(
            Vehicle vehicle, 
            CancellationToken cancellationToken = default);
        Task<Vehicle?> GetByIdAsync(
            Guid vehicleId, 
            CancellationToken cancellationToken = default);
        Task<Vehicle?> UpdateAsync(
            Vehicle vehicle,
            CancellationToken cancellationToken = default);
        Task<Vehicle?> CreateAsync(
            Vehicle vehicle, 
            CancellationToken cancellationToken = default);

        // New: check whether a vehicle with the given VIN already exists
        Task<bool> ExistsByVinAsync(
            string vin,
            CancellationToken cancellationToken = default);
    }
}