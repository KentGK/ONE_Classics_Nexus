<<<<<<< HEAD
﻿using ONE_Classics_Nexus.Domain.Entities;
using ONE_Classics_Nexus.Application.Requests;
=======
using ONE_Classics_Nexus.Domain.Entities;
using ONE_Classics_Nexus.Application.Requests;
using System;
>>>>>>> upgrade-to-NET8-1
using System.Threading;
using System.Threading.Tasks;
using ONE_Classics_Nexus.Application.Requests;

namespace ONE_Classics_Nexus.Application.Abstractions.Repositories;

public interface IVehicleRepository
{
<<<<<<< HEAD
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
=======
    Task<Vehicle> CreateAsync(Vehicle vehicle, CancellationToken ct);
    Task<Vehicle?> GetByIdAsync(Guid vehicleId, CancellationToken ct);
    Task<Vehicle?> UpdateAsync(Vehicle vehicle, CancellationToken ct);
    Task<bool> ArchiveAsync(Guid vehicleId, CancellationToken ct);
    Task<(IReadOnlyList<Vehicle> Items, int TotalCount)> ListAsync(
        int page, int pageSize, string make, string model, int? year,
        string titleStatus, CancellationToken ct);
    /// <summary>Lists vehicles using the supplied filters and sorting options.</summary>
    Task<(IReadOnlyList<Vehicle> Items, int TotalCount)> ListAsync(
        int page, int pageSize, string? search, string? vin, int? yearFrom, int? yearTo,
        string? make, string? model, string? series, Guid? vehicleTypeId, string? bodyStyle,
        int? year, int? mileage, string? exteriorColor, bool? hasRedFlags, string? titleStatus,
        string? sortBy, string? sortDirection, CancellationToken cancellationToken);
    Task<bool> MergeAsync(Guid sourceVehicleId, Guid targetVehicleId, CancellationToken ct);
    Task<(IReadOnlyList<Vehicle> Items, int TotalCount)> SearchAsync(
        SearchVehiclesRequest request, CancellationToken cancellationToken);
}
>>>>>>> upgrade-to-NET8-1
