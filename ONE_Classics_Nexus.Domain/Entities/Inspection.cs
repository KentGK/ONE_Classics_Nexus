using System;
using System.Collections.Generic;

namespace ONE_Classics_Nexus.Domain.Entities
{
    public sealed class Inspection
    {
        public Guid InspectionId { get; set; }
        public Guid AppraisalId { get; set; }
        public Guid InspectionTemplateId { get; set; }
        public Guid? InspectedByUserId { get; set; }
        public string InspectionType { get; set; } = "Standard";
<<<<<<< HEAD
        public string Status { get; set; } = "Draft";
        public string? InspectionLocation { get; set; }
        public DateTime? InspectedOnUtc { get; set; }
        public decimal? CompletionPercentage { get; set; }
        public decimal? OverallConditionScore { get; set; }
        public bool HasRedFlags { get; set; }
        public string? SummaryNotes { get; set; }
        public long RowVersion { get; set; } = 1;
=======
        public string Status { get; set; } = string.Empty;
        public string? InspectionLocation { get; set; }
        public DateTime? InspectedOnUtc { get; set; }
        public string? SummaryNotes { get; set; }
>>>>>>> upgrade-to-NET8-1
        public DateTime CreatedAtUtc { get; set; }
        public DateTime UpdatedAtUtc { get; set; }
        public decimal? CompletionPercentage { get; set; }
        public decimal? OverallConditionScore { get; set; }
        public bool HasRedFlags { get; set; }
        public long RowVersion { get; set; } = 1;
        public List<ConditionScore> ConditionScores { get; set; } = new List<ConditionScore>();
        public static Inspection Create(Guid appraisalId, string inspectionType = null)
        {
            if (appraisalId == Guid.Empty)
                throw new ArgumentException("AppraisalId is required.", nameof(appraisalId));

            var now = DateTime.UtcNow;

            return new Inspection
            {
                InspectionId = Guid.NewGuid(),
                AppraisalId = appraisalId,
                InspectionType = string.IsNullOrWhiteSpace(inspectionType) ? "Standard" : inspectionType.Trim(),
                RowVersion = 1,
                CreatedAtUtc = now,
                UpdatedAtUtc = now,
                ConditionScores = new List<ConditionScore>()
            };
        }
<<<<<<< HEAD

        public static Inspection Create(
            Guid appraisalId,
            Guid inspectionTemplateId,
            string inspectionType,
            Guid? inspectedByUserId,
            string status,
            string? inspectionLocation,
            string? summaryNotes)
        {
            if (inspectionTemplateId == Guid.Empty)
                throw new ArgumentException("InspectionTemplateId is required.", nameof(inspectionTemplateId));

            var inspection = Create(appraisalId, inspectionType);
            inspection.InspectionTemplateId = inspectionTemplateId;
            inspection.InspectedByUserId = inspectedByUserId;
            inspection.Status = string.IsNullOrWhiteSpace(status) ? "Draft" : status.Trim();
            inspection.InspectionLocation = string.IsNullOrWhiteSpace(inspectionLocation) ? null : inspectionLocation.Trim();
            inspection.SummaryNotes = string.IsNullOrWhiteSpace(summaryNotes) ? null : summaryNotes.Trim();
            return inspection;
        }

=======
>>>>>>> upgrade-to-NET8-1
        public void ReplaceScores(IEnumerable<ConditionScore> scores)
        {
            if (scores is null)
                throw new ArgumentNullException(nameof(scores));

            // Avoid LINQ dependency by constructing a List directly
            ConditionScores = new List<ConditionScore>(scores);
            UpdatedAtUtc = DateTime.UtcNow;
        }

        public void AddConditionScore(ConditionScore score)
        {
            ArgumentNullException.ThrowIfNull(score);

            if (score.InspectionId != InspectionId)
                throw new ArgumentException("Condition score belongs to a different inspection.", nameof(score));

            ConditionScores.Add(score);
            UpdatedAtUtc = DateTime.UtcNow;
            RowVersion++;
        }

        public void RemoveConditionScore(ConditionScore score)
        {
            ArgumentNullException.ThrowIfNull(score);

            if (ConditionScores.Remove(score))
            {
                UpdatedAtUtc = DateTime.UtcNow;
                RowVersion++;
            }
        }
    }
}
