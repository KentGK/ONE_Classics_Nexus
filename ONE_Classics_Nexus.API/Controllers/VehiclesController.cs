using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using ONE_Classics_Nexus.API.Contracts.Appraisals;
using ONE_Classics_Nexus.API.Contracts.Inspections;
using ONE_Classics_Nexus.API.Contracts.Vehicles;
using ONE_Classics_Nexus.API.ApplicationPorts;
using ONE_Classics_Nexus.API.Validation.Vehicles;
using ONE_Classics_Nexus.Application.Abstractions.Paging;
using ONE_Classics_Nexus.Application.Abstractions.Repositories;
using ONE_Classics_Nexus.Application.Abstractions.Services;
using ONE_Classics_Nexus.Application.Contracts.Vehicles;
using ONE_Classics_Nexus.Application.DTOs;
using ONE_Classics_Nexus.Application.UseCases.Vehicles;
using AppraisalBrowseFilter = ONE_Classics_Nexus.Application.Abstractions.Repositories.AppraisalBrowseFilter;
using ApplicationVehicleDto = ONE_Classics_Nexus.Application.Contracts.Vehicles.VehicleDto;
using SearchVehiclesRequest = ONE_Classics_Nexus.Application.Requests.SearchVehiclesRequest;

namespace ONE_Classics_Nexus.API.Controllers;

[ApiController]
[Route("api/vehicles")]
public sealed class VehiclesController : ControllerBase
{
    private readonly IVehicleService _vehicleService;
    private readonly SearchVehiclesHandler _searchVehiclesHandler;
    private readonly ArchiveVehicleHandler _archiveVehicleHandler;
    private readonly MergeVehicleHandler _mergeVehicleHandler;
    private readonly GetVehicleHistoryHandler _getVehicleHistoryHandler;
    private readonly IAppraisalRepository _appraisalRepository;

    public VehiclesController(
        IVehicleService vehicleService,
        SearchVehiclesHandler searchVehiclesHandler,
        ArchiveVehicleHandler archiveVehicleHandler,
        MergeVehicleHandler mergeVehicleHandler,
        GetVehicleHistoryHandler getVehicleHistoryHandler,
        IAppraisalRepository appraisalRepository)
    {
        _vehicleService = vehicleService ?? throw new ArgumentNullException(nameof(vehicleService));
        _searchVehiclesHandler = searchVehiclesHandler ?? throw new ArgumentNullException(nameof(searchVehiclesHandler));
        _archiveVehicleHandler = archiveVehicleHandler ?? throw new ArgumentNullException(nameof(archiveVehicleHandler));
        _mergeVehicleHandler = mergeVehicleHandler ?? throw new ArgumentNullException(nameof(mergeVehicleHandler));
        _getVehicleHistoryHandler = getVehicleHistoryHandler ?? throw new ArgumentNullException(nameof(getVehicleHistoryHandler));
        _appraisalRepository = appraisalRepository ?? throw new ArgumentNullException(nameof(appraisalRepository));
    }

    [HttpPost]
    [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<VehicleResponse>> Create(
        [FromBody] CreateVehicleRequest request,
        [FromServices] CreateVehicleRequestValidator validator,
        CancellationToken cancellationToken)
    {
        // Other fields retain their existing domain validation and legacy normalization.
        var validation = await validator.ValidateAsync(request, options => options.IncludeProperties(x => x.OdometerUnit, x => x.RestorationLevel), cancellationToken);
        if (!validation.IsValid)
        {
            return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
        }

        var result = await _vehicleService.CreateAsync(ToCommand(request), cancellationToken);
        var response = ToResponse(result);
        return CreatedAtAction(nameof(GetById), new { vehicleId = result.VehicleId }, response);
    }

    [HttpGet]
    [HttpGet("search")]
    public async Task<ActionResult<PagedResult<VehicleSummaryDto>>> Search(
        [FromQuery] SearchVehiclesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _searchVehiclesHandler.HandleAsync(request, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{vehicleId:guid}")]
    [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VehicleResponse>> GetById(Guid vehicleId, CancellationToken cancellationToken)
    {
        var vehicle = await _vehicleService.GetByIdAsync(vehicleId, cancellationToken);
        return vehicle is null ? NotFound() : Ok(ToResponse(vehicle));
    }

    [HttpPut("{vehicleId:guid}")]
    [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VehicleResponse>> Update(
        Guid vehicleId,
        [FromBody] UpdateVehicleRequest request,
        [FromServices] UpdateVehicleRequestValidator validator,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(request, options => options.IncludeProperties(x => x.OdometerUnit, x => x.RestorationLevel), cancellationToken);
        if (!validation.IsValid)
        {
            return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
        }

        var command = ToCommand(vehicleId, request);
        var vehicle = await _vehicleService.UpdateAsync(command, cancellationToken);
        return vehicle is null ? NotFound() : Ok(ToResponse(vehicle));
    }

    [HttpPost("{vehicleId:guid}/archive")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Archive(Guid vehicleId, CancellationToken cancellationToken)
    {
        await _archiveVehicleHandler.HandleAsync(vehicleId, cancellationToken);
        return NoContent();
    }

    [HttpPost("{vehicleId:guid}/merge")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Merge(
        Guid vehicleId,
        [FromBody] MergeVehicleRequest request,
        CancellationToken cancellationToken)
    {
        await _mergeVehicleHandler.HandleAsync(vehicleId, request.TargetVehicleId, cancellationToken);
        return NoContent();
    }

    [HttpGet("{vehicleId:guid}/history")]
    public async Task<ActionResult<VehicleHistoryResponse>> GetHistory(
        Guid vehicleId,
        CancellationToken cancellationToken)
    {
        var history = await _getVehicleHistoryHandler.HandleAsync(vehicleId, cancellationToken);
        return Ok(new VehicleHistoryResponse
        {
            VehicleId = history.VehicleId,
            Events = history.Events.Select(item => new VehicleHistoryEventResponse
            {
                EventType = item.EventType,
                OccurredAtUtc = item.OccurredAtUtc,
                Description = item.Description,
                AppraisalId = item.AppraisalId,
                InspectionId = item.InspectionId
            }).ToArray()
        });
    }

    [HttpGet("{vehicleId:guid}/appraisals")]
    public async Task<ActionResult<AppraisalListResponse>> GetAppraisals(
        Guid vehicleId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (await _vehicleService.GetByIdAsync(vehicleId, cancellationToken) is null)
        {
            return NotFound();
        }

        var result = await _appraisalRepository.BrowseAsync(new AppraisalBrowseFilter
        {
            VehicleId = vehicleId,
            Page = page,
            PageSize = pageSize
        }, cancellationToken);

        return Ok(new AppraisalListResponse
        {
            Items = result.Items.Select(appraisal => new AppraisalResponse
            {
                VehicleId = appraisal.VehicleId,
                AppraisalId = appraisal.AppraisalId,
                AppraisalNumber = appraisal.AppraisalNumber,
                AppraisalRequestId = appraisal.AppraisalRequestId,
                ClientId = appraisal.ClientId,
                AssignedAppraiserId = appraisal.AssignedAppraiserId,
                AssignedReviewerId = appraisal.AssignedReviewerId,
                AppraisalType = appraisal.AppraisalType,
                Status = appraisal.Status,
                IntakeStatus = appraisal.IntakeStatus,
                InspectionStatus = appraisal.InspectionStatus,
                ValuationStatus = appraisal.ValuationStatus,
                ReportStatus = appraisal.ReportStatus,
                EffectiveDateUtc = appraisal.EffectiveDateUtc,
                RowVersion = appraisal.RowVersion,
                CreatedAtUtc = appraisal.CreatedAtUtc,
                UpdatedAtUtc = appraisal.UpdatedAtUtc
            }).ToArray(),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        });
    }

    [HttpGet("{vehicleId:guid}/inspections")]
    [ProducesResponseType(typeof(InspectionListResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InspectionListResponse>> GetInspections(
        Guid vehicleId,
        [FromServices] IInspectionApiService inspectionService,
        CancellationToken cancellationToken)
    {
        if (await _vehicleService.GetByIdAsync(vehicleId, cancellationToken) is null)
        {
            return NotFound();
        }

        return Ok(await inspectionService.GetByVehicleIdAsync(vehicleId, cancellationToken));
    }

    private static CreateVehicleCommand ToCommand(CreateVehicleRequest request) => new()
    {
        VehicleTypeId = request.VehicleTypeId,
        Vin = request.Vin,
        ChassisNumber = request.ChassisNumber,
        BodyNumber = request.BodyNumber,
        EngineNumber = request.EngineNumber,
        Year = request.Year,
        Make = request.Make,
        Marque = request.Marque,
        Model = request.Model,
        Trim = request.Trim,
        SeriesName = request.SeriesName,
        BodyStyle = request.BodyStyle,
        Drivetrain = request.Drivetrain,
        Engine = request.Engine,
        Transmission = request.Transmission,
        Mileage = request.Mileage,
        OdometerUnit = request.OdometerUnit,
        OdometerStatus = request.OdometerStatus,
        ExteriorColor = request.ExteriorColor,
        InteriorColor = request.InteriorColor,
        TitleStatus = request.TitleStatus,
        AuthenticityProfile = request.AuthenticityProfile,
        OriginalityProfile = request.OriginalityProfile,
        RestorationLevel = request.RestorationLevel,
        DocumentationLevel = request.DocumentationLevel,
        OverallConditionScore = request.OverallConditionScore,
        HasRedFlags = request.HasRedFlags,
        VehicleStatus = request.VehicleStatus,
        Notes = request.Notes,
        OwnershipNotes = request.OwnershipNotes
    };

    private static UpdateVehicleCommand ToCommand(Guid vehicleId, UpdateVehicleRequest request) => new()
    {
        VehicleId = vehicleId,
        RowVersion = request.RowVersion,
        VehicleTypeId = request.VehicleTypeId,
        Vin = request.Vin,
        ChassisNumber = request.ChassisNumber,
        BodyNumber = request.BodyNumber,
        EngineNumber = request.EngineNumber,
        Year = request.Year,
        Make = request.Make,
        Marque = request.Marque,
        Model = request.Model,
        Trim = request.Trim,
        SeriesName = request.SeriesName,
        BodyStyle = request.BodyStyle,
        Drivetrain = request.Drivetrain,
        Engine = request.Engine,
        Transmission = request.Transmission,
        Mileage = request.Mileage,
        OdometerUnit = request.OdometerUnit,
        OdometerStatus = request.OdometerStatus,
        ExteriorColor = request.ExteriorColor,
        InteriorColor = request.InteriorColor,
        TitleStatus = request.TitleStatus,
        AuthenticityProfile = request.AuthenticityProfile,
        OriginalityProfile = request.OriginalityProfile,
        RestorationLevel = request.RestorationLevel,
        DocumentationLevel = request.DocumentationLevel,
        OverallConditionScore = request.OverallConditionScore,
        HasRedFlags = request.HasRedFlags,
        VehicleStatus = request.VehicleStatus,
        Notes = request.Notes,
        OwnershipNotes = request.OwnershipNotes
    };

    private static VehicleResponse ToResponse(ApplicationVehicleDto vehicle) => new()
    {
        VehicleId = vehicle.VehicleId,
        VehicleTypeId = vehicle.VehicleTypeId,
        Vin = vehicle.Vin,
        ChassisNumber = vehicle.ChassisNumber,
        BodyNumber = vehicle.BodyNumber,
        EngineNumber = vehicle.EngineNumber,
        Year = vehicle.Year,
        Make = vehicle.Make,
        Marque = vehicle.Marque,
        Model = vehicle.Model,
        Trim = vehicle.Trim,
        SeriesName = vehicle.SeriesName,
        BodyStyle = vehicle.BodyStyle,
        Drivetrain = vehicle.Drivetrain,
        Engine = vehicle.Engine,
        Transmission = vehicle.Transmission,
        Mileage = vehicle.Mileage,
        OdometerUnit = vehicle.OdometerUnit,
        OdometerStatus = vehicle.OdometerStatus,
        ExteriorColor = vehicle.ExteriorColor,
        InteriorColor = vehicle.InteriorColor,
        TitleStatus = vehicle.TitleStatus,
        AuthenticityProfile = vehicle.AuthenticityProfile,
        OriginalityProfile = vehicle.OriginalityProfile,
        RestorationLevel = vehicle.RestorationLevel,
        DocumentationLevel = vehicle.DocumentationLevel,
        OverallConditionScore = vehicle.OverallConditionScore,
        HasRedFlags = vehicle.HasRedFlags,
        VehicleStatus = vehicle.VehicleStatus,
        Notes = vehicle.Notes,
        OwnershipNotes = vehicle.OwnershipNotes,
        CreatedAtUtc = vehicle.CreatedAtUtc,
        UpdatedAtUtc = vehicle.UpdatedAtUtc,
        RowVersion = vehicle.RowVersion
    };
}
