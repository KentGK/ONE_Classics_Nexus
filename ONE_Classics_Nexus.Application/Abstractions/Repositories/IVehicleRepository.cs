using ONE_Classics_Nexus.Domain.Entities;
using ONE_Classics_Nexus.Application.Requests;
using System.Threading;
using System.Threading.Tasks;

namespace ONE_Classics_Nexus.Application.Abstractions.Repositories;

public interface IVehicleRepository
{
    Task<Vehicle> CreateAsync(
        Vehicle vehicle, 
        CancellationToken ct);
    Task<Vehicle?> GetByIdAsync(
        Guid vehicleId, 
        CancellationToken ct);
    Task<Vehicle?> UpdateAsync(
        Vehicle vehicle, 
        CancellationToken ct);
    Task<bool> ArchiveAsync(
        Guid vehicleId, 
        long expectedRowVersion,
        CancellationToken ct);
    Task<bool> MergeAsync(
        Guid sourceVehicleId, 
        Guid targetVehicleId, CancellationToken ct = default);
    Task<(IReadOnlyList<Vehicle> Items, int TotalCount)> SearchAsync(
        SearchVehiclesRequest request,
        CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Vehicle> Items, int TotalCount)> ListAsync(
        int page,
        int pageSize,
        string make,
        string model,
        int? year,
        string titleStatus,
        CancellationToken cancellationToken);
}