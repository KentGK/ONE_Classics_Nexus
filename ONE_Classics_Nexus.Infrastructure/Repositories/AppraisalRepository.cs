using Dapper;
using ONE_Classics_Nexus.Application.Abstractions.Repositories;
using ONE_Classics_Nexus.Domain.Entities;
using ONE_Classics_Nexus.Infrastructure.Database;

namespace ONE_Classics_Nexus.Infrastructure.Repositories.Appraisal;

public sealed class AppraisalRepository : IAppraisalRepository
{
    private readonly MySqlConnectionFactory _factory;

    public AppraisalRepository(MySqlConnectionFactory factory)
    {
        _factory = factory;
    }

    public Task<ONE_Classics_Nexus.Domain.Entities.Appraisal> CreateAsync(
        ONE_Classics_Nexus.Domain.Entities.Appraisal appraisal,
        CancellationToken ct)
    {
        return InsertAsync(appraisal, ct);
    }

    public async Task<ONE_Classics_Nexus.Domain.Entities.Appraisal> InsertAsync(
        ONE_Classics_Nexus.Domain.Entities.Appraisal appraisal,
        CancellationToken cancellationToken = default)
    {
        if (appraisal is null) throw new ArgumentNullException(nameof(appraisal));

        // Ensure required defaults align with DB schema defaults
        if (appraisal.AppraisalId == Guid.Empty)
            appraisal.AppraisalId = Guid.NewGuid();

        var now = DateTime.UtcNow;
        if (appraisal.CreatedAtUtc == default)
            appraisal.CreatedAtUtc = now;

        if (appraisal.UpdatedAtUtc == default)
            appraisal.UpdatedAtUtc = now;

        if (appraisal.RowVersion <= 0)
            appraisal.RowVersion = 1;

        const string sql = """
            INSERT INTO appraisals
            (
                appraisal_id,
                appraisal_number,
                appraisal_request_id,
                vehicle_id,
                client_id,
                assigned_appraiser_id,
                assigned_reviewer_id,
                appraisal_type,
                status,
                intake_status,
                inspection_status,
                valuation_status,
                report_status,
                effective_date_utc,
                row_version,
                created_at_utc,
                updated_at_utc
            )
            VALUES
            (
                @AppraisalId,
                @AppraisalNumber,
                @AppraisalRequestId,
                @VehicleId,
                @ClientId,
                @AssignedAppraiserId,
                @AssignedReviewerId,
                @AppraisalType,
                @Status,
                @IntakeStatus,
                @InspectionStatus,
                @ValuationStatus,
                @ReportStatus,
                @EffectiveDateUtc,
                @RowVersion,
                @CreatedAtUtc,
                @UpdatedAtUtc
            );
            """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(cancellationToken);

        await conn.ExecuteAsync(new CommandDefinition(
            sql,
            ToParameters(appraisal),
            cancellationToken: cancellationToken));

        return appraisal;
    }

    private object? ToParameters(ONE_Classics_Nexus.Domain.Entities.Appraisal appraisal)
    {
        return AppraisalRepository.ToParametersStatic(appraisal);
    }

    private static object ToParametersStatic(ONE_Classics_Nexus.Domain.Entities.Appraisal appraisal)
    {
        return new
        {
            AppraisalId = appraisal.AppraisalId.ToString(),
            AppraisalNumber = appraisal.AppraisalNumber,
            AppraisalRequestId = appraisal.AppraisalRequestId.HasValue ? appraisal.AppraisalRequestId.Value.ToString() : null,
            VehicleId = appraisal.VehicleId.ToString(),
            ClientId = appraisal.ClientId.HasValue ? appraisal.ClientId.Value.ToString() : null,
            AssignedAppraiserId = appraisal.AssignedAppraiserId.HasValue ? appraisal.AssignedAppraiserId.Value.ToString() : null,
            AssignedReviewerId = appraisal.AssignedReviewerId.HasValue ? appraisal.AssignedReviewerId.Value.ToString() : null,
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

    public async Task<ONE_Classics_Nexus.Domain.Entities.Appraisal?> GetByIdAsync(
        Guid appraisalId,
        CancellationToken ct)
    {
        const string sql = """
            SELECT
                appraisal_id            AS AppraisalId,
                appraisal_number        AS AppraisalNumber,
                appraisal_request_id    AS AppraisalRequestId,
                vehicle_id              AS VehicleId,
                client_id               AS ClientId,
                assigned_appraiser_id   AS AssignedAppraiserId,
                assigned_reviewer_id    AS AssignedReviewerId,
                appraisal_type          AS AppraisalType,
                status                  AS Status,
                intake_status           AS IntakeStatus,
                inspection_status       AS InspectionStatus,
                valuation_status        AS ValuationStatus,
                report_status           AS ReportStatus,
                effective_date_utc      AS EffectiveDateUtc,
                row_version             AS RowVersion,
                created_at_utc          AS CreatedAtUtc,
                updated_at_utc          AS UpdatedAtUtc
            FROM appraisals
            WHERE appraisal_id = @AppraisalId;
            """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(ct);

        return await conn.QuerySingleOrDefaultAsync<ONE_Classics_Nexus.Domain.Entities.Appraisal>(
            new CommandDefinition(
                sql,
                new { AppraisalId = appraisalId.ToString() },
                cancellationToken: ct));
    }

    public async Task<ONE_Classics_Nexus.Domain.Entities.Appraisal?> UpdateAsync(
        ONE_Classics_Nexus.Domain.Entities.Appraisal appraisal,
        CancellationToken cancellationToken = default)
    {
        if (appraisal is null) throw new ArgumentNullException(nameof(appraisal));

        // Ensure UpdatedAtUtc is current per DB ON UPDATE semantics
        appraisal.UpdatedAtUtc = DateTime.UtcNow;

        const string sql = """
            UPDATE appraisals
            SET
                appraisal_number = @AppraisalNumber,
                appraisal_request_id = @AppraisalRequestId,
                vehicle_id = @VehicleId,
                client_id = @ClientId,
                assigned_appraiser_id = @AssignedAppraiserId,
                assigned_reviewer_id = @AssignedReviewerId,
                appraisal_type = @AppraisalType,
                status = @Status,
                intake_status = @IntakeStatus,
                inspection_status = @InspectionStatus,
                valuation_status = @ValuationStatus,
                report_status = @ReportStatus,
                effective_date_utc = @EffectiveDateUtc,
                row_version = row_version + 1,
                updated_at_utc = @UpdatedAtUtc
            WHERE appraisal_id = @AppraisalId
              AND row_version = @RowVersion;
            """;

        using var conn = _factory.Create();
        await conn.OpenAsync(cancellationToken);

        var affected = await conn.ExecuteAsync(new CommandDefinition(
            sql,
            ToParameters(appraisal),
            cancellationToken: cancellationToken));

        if (affected == 0)
            return null;

        // DB incremented row_version; mirror the change in the entity.
        appraisal.RowVersion++;

        return appraisal;
    }
}