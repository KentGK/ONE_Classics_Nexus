using ONE_Classics_Nexus.API.ApplicationPorts;
using ONE_Classics_Nexus.API.Contracts.Appraisals;
using ONE_Classics_Nexus.Application.Abstractions.Repositories;
using AppraisalEntity = ONE_Classics_Nexus.Domain.Entities.Appraisal;

namespace ONE_Classics_Nexus.API.Services;

public sealed class AppraisalApiService : IAppraisalApiService
{
    private readonly IAppraisalRepository _appraisalRepository;

    public AppraisalApiService(IAppraisalRepository appraisalRepository)
    {
        _appraisalRepository = appraisalRepository;
    }

    public async Task<AppraisalResponse> CreateAsync(
        CreateAppraisalRequest request,
        CancellationToken cancellationToken)
    {
        var utcNow = DateTime.UtcNow;

        var appraisal = new AppraisalEntity
        {
            AppraisalId = Guid.NewGuid(),
            AppraisalRequestId = request.AppraisalRequestId,
            VehicleId = request.VehicleId,
            ClientId = request.ClientId,
            AssignedAppraiserId = request.AssignedAppraiserId,
            AssignedReviewerId = request.AssignedReviewerId,
            AppraisalType = request.AppraisalType,
            Status = request.Status,
            IntakeStatus = request.IntakeStatus,
            InspectionStatus = request.InspectionStatus,
            ValuationStatus = request.ValuationStatus,
            ReportStatus = request.ReportStatus,
            EffectiveDateUtc = request.EffectiveDateUtc,
            RowVersion = 1,
            CreatedAtUtc = utcNow,
            UpdatedAtUtc = utcNow
        };

        var inserted = await _appraisalRepository.InsertAsync(appraisal, cancellationToken);

        return MapToResponse(inserted);
    }

    public async Task<AppraisalResponse?> GetByIdAsync(
        Guid appraisalId,
        CancellationToken cancellationToken)
    {
        var appraisal = await _appraisalRepository.GetByIdAsync(
            appraisalId, 
            cancellationToken);

        return appraisal is null ? null : MapToResponse(appraisal);
    }

    public async Task<bool> UpdateAsync(
        Guid appraisalId,
        UpdateAppraisalRequest request,
        CancellationToken cancellationToken)
    {
        var appraisal = await _appraisalRepository.GetByIdAsync(
            appraisalId, 
            cancellationToken);

        if (appraisal is null)
        {
            return false;
        }

        appraisal.AppraisalNumber = request.AppraisalNumber;
        appraisal.AppraisalRequestId = request.AppraisalRequestId;
        appraisal.VehicleId = request.VehicleId;
        appraisal.ClientId = request.ClientId;
        appraisal.AssignedAppraiserId = request.AssignedAppraiserId;
        appraisal.AssignedReviewerId = request.AssignedReviewerId;
        appraisal.AppraisalType = request.AppraisalType;
        appraisal.Status = request.Status;
        appraisal.IntakeStatus = request.IntakeStatus;
        appraisal.InspectionStatus = request.InspectionStatus;
        appraisal.ValuationStatus = request.ValuationStatus;
        appraisal.ReportStatus = request.ReportStatus;
        appraisal.EffectiveDateUtc = request.EffectiveDateUtc;
        appraisal.RowVersion = request.RowVersion;
        appraisal.UpdatedAtUtc = DateTime.UtcNow;

        var updated = await _appraisalRepository.UpdateAsync(appraisal, cancellationToken);

        return updated is not null;
    }

    private static AppraisalResponse MapToResponse(AppraisalEntity appraisal)
    {
        return new AppraisalResponse
        {
            AppraisalId = appraisal.AppraisalId,
            AppraisalNumber = appraisal.AppraisalNumber,
            AppraisalRequestId = appraisal.AppraisalRequestId,
            VehicleId = appraisal.VehicleId,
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
        };
    }
}