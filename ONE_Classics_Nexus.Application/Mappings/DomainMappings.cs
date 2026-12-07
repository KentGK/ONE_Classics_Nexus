using ONE_Classics_Nexus.Application.DTOs;
using ONE_Classics_Nexus.Domain.Entities;
using System.Linq;

namespace ONE_Classics_Nexus.Application.Mappings;

public static class DomainMappings
{
    public static VehicleDto ToDto(this Vehicle vehicle) => new(
        vehicle.VehicleId,
        vehicle.Vin ?? string.Empty,
        vehicle.Year,
        vehicle.Make,
        vehicle.Model,
        vehicle.Trim,
        vehicle.SeriesName,
        vehicle.BodyStyle,
        vehicle.Drivetrain,
        vehicle.Engine,
        vehicle.Transmission,
        vehicle.Mileage,
        vehicle.OdometerUnit,
        vehicle.ExteriorColor,
        vehicle.InteriorColor,
        vehicle.TitleStatus,
        vehicle.CreatedAtUtc)
    {
        VehicleTypeId = vehicle.VehicleTypeId,
        ChassisNumber = vehicle.ChassisNumber,
        BodyNumber = vehicle.BodyNumber,
        EngineNumber = vehicle.EngineNumber,
        Marque = vehicle.Marque,
        SeriesName = vehicle.SeriesName,
        Mileage = vehicle.Mileage,
        OdometerUnit = vehicle.OdometerUnit,
        OdometerStatus = vehicle.OdometerStatus,
        ExteriorColor = vehicle.ExteriorColor,
        InteriorColor = vehicle.InteriorColor,
        AuthenticityProfile = vehicle.AuthenticityProfile,
        OriginalityProfile = vehicle.OriginalityProfile,
        RestorationLevel = vehicle.RestorationLevel,
        DocumentationLevel = vehicle.DocumentationLevel,
        OverallConditionScore = vehicle.OverallConditionScore,
        HasRedFlags = vehicle.HasRedFlags,
        Notes = vehicle.Notes,
        OwnershipNotes = vehicle.OwnershipNotes,
        VehicleStatus = vehicle.VehicleStatus,
        RowVersion = vehicle.RowVersion,
        UpdatedAtUtc = vehicle.UpdatedAtUtc
    };

    public static VehicleSummaryDto ToSummaryDto(this Vehicle vehicle) => new(
        vehicle.VehicleId,
        vehicle.Vin ?? string.Empty,
        vehicle.Year,
        vehicle.Make,
        vehicle.Model,
        vehicle.Trim,
        vehicle.BodyStyle,
        vehicle.TitleStatus);

    public static AppraisalDto ToDto(this Appraisal appraisal) => new(
        appraisal.AppraisalId,
        appraisal.AppraisalNumber,
        appraisal.AppraisalRequestId,
        appraisal.VehicleId,
        appraisal.ClientId,
        appraisal.AssignedAppraiserId,
        appraisal.AssignedReviewerId,
        appraisal.AppraisalType,
        appraisal.Status,
        appraisal.IntakeStatus,
        appraisal.InspectionStatus,
        appraisal.ValuationStatus,
        appraisal.ReportStatus,
        appraisal.EffectiveDateUtc,
        appraisal.RowVersion,
        appraisal.CreatedAtUtc,
        appraisal.UpdatedAtUtc);

    public static AppraisalDetailDto ToDetailDto(this Appraisal appraisal, Vehicle vehicle) => new(
        appraisal.AppraisalId,
        appraisal.VehicleId,
        appraisal.AppraisalNumber,
        appraisal.AppraisalRequestId,
        appraisal.ClientId,
        appraisal.AssignedAppraiserId,
        appraisal.AssignedReviewerId,
        appraisal.AppraisalType,
        appraisal.Status,
        appraisal.IntakeStatus,
        appraisal.InspectionStatus,
        appraisal.ValuationStatus,
        appraisal.ReportStatus,
        appraisal.EffectiveDateUtc,
        appraisal.RowVersion,
        appraisal.CreatedAtUtc,
        appraisal.UpdatedAtUtc,
        vehicle.ToDto());

    public static ConditionScoreDto ToDto(this ConditionScore score) => new(
        score.ConditionScoreId,
        score.InspectionId,
        score.SystemNumber,
        score.SystemKey,
        score.Score0To5,
        score.Weight,
        score.IsRedFlag,
        score.Notes);

    public static InspectionDto ToDto(this Inspection inspection) => new(
        inspection.InspectionId,
        inspection.AppraisalId,
        inspection.InspectionType,
        inspection.CreatedAtUtc,
        inspection.UpdatedAtUtc,
        inspection.ConditionScores.Select(ToDto).ToList());
}
