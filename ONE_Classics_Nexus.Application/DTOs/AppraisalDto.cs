using System;

namespace ONE_Classics_Nexus.Application.DTOs;

public sealed record AppraisalDto(
    Guid AppraisalId,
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
    long RowVersion,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
