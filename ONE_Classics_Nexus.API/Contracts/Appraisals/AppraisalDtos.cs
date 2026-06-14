namespace ONE_Classics_Nexus.API.Contracts.Appraisals;

public sealed record CreateAppraisalRequest(
    Guid VehicleId,
    Guid? AppraisalRequestId,
    Guid? ClientId,
    Guid? AssignedAppraiserId,
    Guid? AssignedReviewerId,
    string AppraisalType,
    string Status,
    string? IntakeStatus,
    string? InspectionStatus,
    string? ValuationStatus,
    string? ReportStatus,
    DateTime? EffectiveDateUtc);

public sealed record UpdateAppraisalRequest(
    string? AppraisalNumber,
    Guid? AppraisalRequestId,
    Guid VehicleId,
    Guid? ClientId,
    Guid? AssignedAppraiserId,
    Guid? AssignedReviewerId,
    string AppraisalType,
    string Status,
    string? IntakeStatus,
    string? InspectionStatus,
    string? ValuationStatus,
    string? ReportStatus,
    DateTime? EffectiveDateUtc,
    long RowVersion);