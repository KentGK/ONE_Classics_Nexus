using ONE_Classics_Nexus.Application.Abstractions.Repositories;
using ONE_Classics_Nexus.Application.DTOs;
using ONE_Classics_Nexus.Application.Exceptions;
using ONE_Classics_Nexus.Application.Mappings;
using ONE_Classics_Nexus.Application.Requests;
using ONE_Classics_Nexus.Domain.Constants;
using ONE_Classics_Nexus.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ONE_Classics_Nexus.Application.UseCases.Vehicles;

public sealed class CreateVehicleHandler
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IVehicleTypeRepository _vehicleTypeRepository;

    public CreateVehicleHandler(IVehicleRepository vehicleRepository, IVehicleTypeRepository vehicleTypeRepository)
    {
        _vehicleRepository = vehicleRepository;
        _vehicleTypeRepository = vehicleTypeRepository;
    }

    public async Task<VehicleDto> HandleAsync(CreateVehicleRequest request, CancellationToken ct)
    {
        Validate(request);

        try
        {
            var vehicle = Vehicle.Create(
                vehicleTypeId: request.VehicleTypeId,
                vin: request.Vin,
                year: request.Year,
                make: request.Make,
                marque: request.Marque,
                model: request.Model,
                trim: request.Trim,
                seriesName: request.SeriesName,
                bodyStyle: request.BodyStyle,
                chassisNumber: request.ChassisNumber,
                bodyNumber: request.BodyNumber,
                engineNumber: request.EngineNumber,
                engine: request.Engine,
                transmission: request.Transmission,
                drivetrain: request.Drivetrain,
                mileage: request.Mileage,
                odometerUnit: request.OdometerUnit,
                odometerStatus: request.OdometerStatus,
                exteriorColor: request.ExteriorColor,
                interiorColor: request.InteriorColor,
                titleStatus: request.TitleStatus,
                authenticityProfile: request.AuthenticityProfile,
                originalityProfile: request.OriginalityProfile,
                restorationLevel: request.RestorationLevel,
                documentationLevel: request.DocumentationLevel,
                overallConditionScore: request.OverallConditionScore,
                hasRedFlags: request.HasRedFlags,
                notes: request.Notes,
                ownershipNotes: request.OwnershipNotes,
                nowUtc: null);

            if (!string.IsNullOrWhiteSpace(request.VehicleStatus))
            {
                vehicle.VehicleStatus = VehicleStatuses.Normalize(request.VehicleStatus)
                    ?? throw new ValidationException("Vehicle status is not supported.");
            }

            var created = await _vehicleRepository.CreateAsync(vehicle, ct);
            return created.ToDto();
        }
        catch (ArgumentException ex)
        {
            throw new ValidationException(ex.Message);
        }
    }

    private static void Validate(CreateVehicleRequest request)
    {
        if (request is null)
            throw new ValidationException("Request is required.");

        if (request.Year < 1886 || request.Year > 2100)
            throw new ValidationException("Year is out of range.");

        if (string.IsNullOrWhiteSpace(request.Make))
            throw new ValidationException("Make is required.");

        if (string.IsNullOrWhiteSpace(request.Model))
            throw new ValidationException("Model is required.");

        if (request.Mileage < 0)
            throw new ValidationException("Mileage cannot be negative.");
    }
}
