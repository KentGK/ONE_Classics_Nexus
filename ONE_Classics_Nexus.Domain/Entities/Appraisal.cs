using System;

namespace ONE_Classics_Nexus.Domain.Entities;

public sealed class Appraisal
{
    public Guid AppraisalId { get; set; }

    public string? AppraisalNumber { get; set; }

    public Guid? AppraisalRequestId { get; set; }

    public Guid VehicleId { get; set; }

    public Guid? ClientId { get; set; }

    public Guid? AssignedAppraiserId { get; set; }

    public Guid? AssignedReviewerId { get; set; }

    public string AppraisalType { get; set; } = "Standard";

    public string Status { get; set; } = "Draft";

    public string? IntakeStatus { get; set; }

    public string? InspectionStatus { get; set; }

    public string? ValuationStatus { get; set; }

    public string? ReportStatus { get; set; }

    public DateTime? EffectiveDateUtc { get; set; }

    public long RowVersion { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public static Appraisal Create(
        Guid vehicleId,
        string appraisalType = "Standard")
    {
        if (vehicleId == Guid.Empty)
        {
            throw new ArgumentException(
                "VehicleId is required.",
                nameof(vehicleId));
        }

        if (string.IsNullOrWhiteSpace(appraisalType))
        {
            throw new ArgumentException(
                "AppraisalType is required.",
                nameof(appraisalType));
        }

        var now = DateTime.UtcNow;

        return new Appraisal
        {
            AppraisalId = Guid.NewGuid(),

            VehicleId = vehicleId,

            AppraisalType = appraisalType.Trim(),

            Status = "Draft",

            IntakeStatus = "Open",

            InspectionStatus = "NotStarted",

            ValuationStatus = "NotStarted",

            ReportStatus = "NotStarted",

            CreatedAtUtc = now,

            UpdatedAtUtc = now,

            RowVersion = 1
        };
    }

    public void Touch()
    {
        UpdatedAtUtc = DateTime.UtcNow;
        RowVersion++;
    }

    public void SetStatus(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            throw new ArgumentException(
                "Status is required.",
                nameof(status));
        }

        Status = status.Trim();

        Touch();
    }

    public void AssignAppraiser(Guid appraiserId)
    {
        if (appraiserId == Guid.Empty)
        {
            throw new ArgumentException(
                "AssignedAppraiserId is required.",
                nameof(appraiserId));
        }

        AssignedAppraiserId = appraiserId;

        Touch();
    }

    public void AssignReviewer(Guid reviewerId)
    {
        if (reviewerId == Guid.Empty)
        {
            throw new ArgumentException(
                "AssignedReviewerId is required.",
                nameof(reviewerId));
        }

        AssignedReviewerId = reviewerId;

        Touch();
    }

    public void SetEffectiveDate(DateTime effectiveDateUtc)
    {
        EffectiveDateUtc = effectiveDateUtc;

        Touch();
    }
}
