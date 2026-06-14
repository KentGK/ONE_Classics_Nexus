using ONE_Classics_Nexus.Application.DTOs;
using ONE_Classics_Nexus.Domain.Entities;
using System.Linq;

namespace ONE_Classics_Nexus.Application.Mappings;

public static class DomainMappings
{
    public static VehicleDto ToDto(this Vehicle vehicle) => new(
        vehicle.VehicleId,
        vehicle.VehicleTypeId,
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
        vehicle.AuthenticityProfile,
        vehicle.RestorationLevel,
        vehicle.DocumentationLevel,
        vehicle.OverallConditionScore,
        vehicle.HasRedFlags,
        vehicle.Notes,
        vehicle.OwnershipNotes,
        vehicle.CreatedAtUtc,
        vehicle.UpdatedAtUtc);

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