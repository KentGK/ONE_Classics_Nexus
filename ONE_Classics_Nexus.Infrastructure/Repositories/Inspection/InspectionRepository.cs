using Dapper;
using System.Data;
using ONE_Classics_Nexus.Application.Abstractions.Repositories;
using ONE_Classics_Nexus.Infrastructure.Database;
<<<<<<< HEAD
using ConditionScoreEntity = ONE_Classics_Nexus.Domain.Entities.ConditionScore;
=======
using ConditionScore = ONE_Classics_Nexus.Domain.Entities.ConditionScore;
>>>>>>> upgrade-to-NET8-1
using InspectionEntity = ONE_Classics_Nexus.Domain.Entities.Inspection;

namespace ONE_Classics_Nexus.Infrastructure.Repositories.Inspection;

public sealed class InspectionRepository : IInspectionRepository
{
    private readonly MySqlConnectionFactory _factory;

    public InspectionRepository(MySqlConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<InspectionEntity> CreateAsync(
        InspectionEntity inspection,
        CancellationToken cancellationToken)
    {
        const string inspectionSql = """
            INSERT INTO inspections
            (
                inspection_id,
                appraisal_id,
                inspection_template_id,
                inspected_by_user_id,
                inspection_type,
                status,
                inspection_location,
                inspected_on_utc,
                completion_percentage,
                overall_condition_score,
                has_red_flags,
                summary_notes,
                row_version,
                created_at_utc,
                updated_at_utc
            )
            VALUES
            (
                @InspectionId,
                @AppraisalId,
                @InspectionTemplateId,
                @InspectedByUserId,
                @InspectionType,
                @Status,
                @InspectionLocation,
                @InspectedOnUtc,
                @CompletionPercentage,
                @OverallConditionScore,
                @HasRedFlags,
                @SummaryNotes,
                @RowVersion,
                @CreatedAtUtc,
                @UpdatedAtUtc
            );
            """;

        const string scoreSql = """
            INSERT INTO condition_scores
            (
                condition_score_id,
                inspection_id,
                system_number,
                system_key,
                score_0_to_5,
                weight,
                is_red_flag,
                notes
            )
            VALUES
            (
                @ConditionScoreId,
                @InspectionId,
                @SystemNumber,
                @SystemKey,
                @Score0To5,
                @Weight,
                @IsRedFlag,
                @Notes
            );
            """;

        await using var connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await connection.ExecuteAsync(new CommandDefinition(
            inspectionSql,
            new
            {
                InspectionId = inspection.InspectionId.ToString(),
                AppraisalId = inspection.AppraisalId.ToString(),
            InspectionTemplateId = inspection.InspectionTemplateId.ToString(),
            InspectedByUserId = inspection.InspectedByUserId?.ToString(),
                inspection.InspectionType,
            inspection.Status,
            inspection.InspectionLocation,
            inspection.InspectedOnUtc,
            inspection.CompletionPercentage,
            inspection.OverallConditionScore,
            inspection.HasRedFlags,
            inspection.SummaryNotes,
            inspection.RowVersion,
                inspection.CreatedAtUtc,
                inspection.UpdatedAtUtc
            },
            transaction,
            cancellationToken: cancellationToken));

        foreach (var score in inspection.ConditionScores)
        {
            await connection.ExecuteAsync(new CommandDefinition(
                scoreSql,
                new
                {
                    ConditionScoreId = score.ConditionScoreId.ToString(),
                    InspectionId = score.InspectionId.ToString(),
                    score.SystemNumber,
                    score.SystemKey,
                    score.Score0To5,
                    score.Weight,
                    score.IsRedFlag,
                    score.Notes
                },
                transaction,
                cancellationToken: cancellationToken));
        }

        await transaction.CommitAsync(cancellationToken);
        return inspection;
    }

    public async Task SaveScoresAsync(
        Guid inspectionId,
        IReadOnlyList<ConditionScoreEntity> scores,
        CancellationToken cancellationToken)
    {
        const string deleteSql = "DELETE FROM condition_scores WHERE inspection_id = @InspectionId;";
        const string insertSql = """
            INSERT INTO condition_scores
            (
                condition_score_id,
                inspection_id,
                system_number,
                system_key,
                score_0_to_5,
                weight,
                is_red_flag,
                notes
            )
            VALUES
            (
                @ConditionScoreId,
                @InspectionId,
                @SystemNumber,
                @SystemKey,
                @Score0To5,
                @Weight,
                @IsRedFlag,
                @Notes
            );
            """;

        await using var connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await connection.ExecuteAsync(new CommandDefinition(
            deleteSql,
            new { InspectionId = inspectionId.ToString() },
            transaction,
            cancellationToken: cancellationToken));

        foreach (var score in scores)
        {
            await connection.ExecuteAsync(new CommandDefinition(
                insertSql,
                new
                {
                    ConditionScoreId = score.ConditionScoreId.ToString(),
                    InspectionId = inspectionId.ToString(),
                    score.SystemNumber,
                    score.SystemKey,
                    score.Score0To5,
                    score.Weight,
                    score.IsRedFlag,
                    score.Notes
                },
                transaction,
                cancellationToken: cancellationToken));
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<InspectionEntity> InsertAsync(
        InspectionEntity inspection,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(inspection);

        await using var conn = _factory.Create();
        await conn.OpenAsync(cancellationToken);
        await InsertInspectionAsync(inspection, conn, null, cancellationToken);

        return inspection;
    }

    public async Task<InspectionEntity> CreateAsync(
        InspectionEntity inspection,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(inspection);
        ArgumentNullException.ThrowIfNull(inspection.ConditionScores);

        const string scoreSql = """
            INSERT INTO condition_scores
            (
                condition_score_id, inspection_id, system_number, system_key,
                score_0_to_5, weight, is_red_flag, notes
            )
            VALUES
            (
                @ConditionScoreId, @InspectionId, @SystemNumber, @SystemKey,
                @Score0To5, @Weight, @IsRedFlag, @Notes
            );
            """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(ct);
        await using var transaction = await conn.BeginTransactionAsync(ct);

        await InsertInspectionAsync(inspection, conn, transaction, ct);

        foreach (var score in inspection.ConditionScores)
        {
            await conn.ExecuteAsync(new CommandDefinition(
                scoreSql,
                new
                {
                    ConditionScoreId = score.ConditionScoreId.ToString(),
                    InspectionId = inspection.InspectionId.ToString(),
                    score.SystemNumber,
                    score.SystemKey,
                    score.Score0To5,
                    score.Weight,
                    score.IsRedFlag,
                    score.Notes
                },
                transaction: transaction,
                cancellationToken: ct));
        }

        await transaction.CommitAsync(ct);
        return inspection;
    }

    private static async Task InsertInspectionAsync(
        InspectionEntity inspection,
        IDbConnection conn,
        IDbTransaction? transaction,
        CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO inspections
            (
                inspection_id,
                appraisal_id,
                inspection_template_id,
                inspected_by_user_id,
                inspection_type,
                status,
                inspection_location,
                inspected_on_utc,
                completion_percentage,
                overall_condition_score,
                has_red_flags,
                summary_notes,
                row_version,
                created_at_utc,
                updated_at_utc
            )
            VALUES
            (
                @InspectionId,
                @AppraisalId,
                @InspectionTemplateId,
                @InspectedByUserId,
                @InspectionType,
                @Status,
                @InspectionLocation,
                @InspectedOnUtc,
                @CompletionPercentage,
                @OverallConditionScore,
                @HasRedFlags,
                @SummaryNotes,
                @RowVersion,
                @CreatedAtUtc,
                @UpdatedAtUtc
            );
            """;

        await conn.ExecuteAsync(new CommandDefinition(
            sql,
            ToParameters(inspection),
            transaction: transaction,
            cancellationToken: cancellationToken));
    }

    public async Task<InspectionEntity?> GetByIdAsync(
        Guid inspectionId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                inspection_id AS InspectionId,
                appraisal_id AS AppraisalId,
                inspection_template_id AS InspectionTemplateId,
                inspected_by_user_id AS InspectedByUserId,
                inspection_type AS InspectionType,
                status AS Status,
                inspection_location AS InspectionLocation,
                inspected_on_utc AS InspectedOnUtc,
                completion_percentage AS CompletionPercentage,
                overall_condition_score AS OverallConditionScore,
                has_red_flags AS HasRedFlags,
                summary_notes AS SummaryNotes,
                row_version AS RowVersion,
                created_at_utc AS CreatedAtUtc,
                updated_at_utc AS UpdatedAtUtc
            FROM inspections
            WHERE inspection_id = @InspectionId;
            """;

        const string scoresSql = """
            SELECT
                condition_score_id AS ConditionScoreId,
                inspection_id AS InspectionId,
                system_number AS SystemNumber,
                system_key AS SystemKey,
                score_0_to_5 AS Score0To5,
                weight AS Weight,
                is_red_flag AS IsRedFlag,
                notes AS Notes
            FROM condition_scores
            WHERE inspection_id = @InspectionId
            ORDER BY system_number;
            """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(cancellationToken);

        var inspection = await conn.QuerySingleOrDefaultAsync<InspectionEntity>(
            new CommandDefinition(
                sql,
                new { InspectionId = inspectionId.ToString() },
                cancellationToken: cancellationToken));

        if (inspection is null)
            return null;

        var scores = await conn.QueryAsync<ConditionScore>(
            new CommandDefinition(
                scoresSql,
                new { InspectionId = inspectionId.ToString() },
                cancellationToken: cancellationToken));

        inspection.ConditionScores = scores.ToList();
        return inspection;
    }

    public async Task<IReadOnlyList<InspectionEntity>> GetByAppraisalIdAsync(
        Guid appraisalId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                inspection_id AS InspectionId,
                appraisal_id AS AppraisalId,
                inspection_template_id AS InspectionTemplateId,
                inspected_by_user_id AS InspectedByUserId,
                inspection_type AS InspectionType,
                status AS Status,
                inspection_location AS InspectionLocation,
                inspected_on_utc AS InspectedOnUtc,
                completion_percentage AS CompletionPercentage,
                overall_condition_score AS OverallConditionScore,
                has_red_flags AS HasRedFlags,
                summary_notes AS SummaryNotes,
                row_version AS RowVersion,
                created_at_utc AS CreatedAtUtc,
                updated_at_utc AS UpdatedAtUtc
            FROM inspections
            WHERE appraisal_id = @AppraisalId
            ORDER BY created_at_utc DESC;
            """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(cancellationToken);

        var rows = await conn.QueryAsync<InspectionEntity>(
            new CommandDefinition(
                sql,
                new { AppraisalId = appraisalId.ToString() },
                cancellationToken: cancellationToken));

        return rows.ToArray();
    }

    public async Task<IReadOnlyList<InspectionEntity>> GetByVehicleIdAsync(
        Guid vehicleId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                i.inspection_id AS InspectionId,
                i.appraisal_id AS AppraisalId,
                i.inspection_template_id AS InspectionTemplateId,
                i.inspected_by_user_id AS InspectedByUserId,
                i.inspection_type AS InspectionType,
                i.status AS Status,
                i.inspection_location AS InspectionLocation,
                i.inspected_on_utc AS InspectedOnUtc,
                i.completion_percentage AS CompletionPercentage,
                i.overall_condition_score AS OverallConditionScore,
                i.has_red_flags AS HasRedFlags,
                i.summary_notes AS SummaryNotes,
                i.row_version AS RowVersion,
                i.created_at_utc AS CreatedAtUtc,
                i.updated_at_utc AS UpdatedAtUtc
            FROM inspections i
            INNER JOIN appraisals a ON a.appraisal_id = i.appraisal_id
            WHERE a.vehicle_id = @VehicleId
            ORDER BY i.created_at_utc DESC;
            """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(cancellationToken);

        var rows = await conn.QueryAsync<InspectionEntity>(
            new CommandDefinition(
                sql,
                new { VehicleId = vehicleId.ToString() },
                cancellationToken: cancellationToken));

        return rows.ToArray();
    }

    public async Task<IReadOnlyList<InspectionEntity>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                inspection_id AS InspectionId,
                appraisal_id AS AppraisalId,
                inspection_template_id AS InspectionTemplateId,
                inspected_by_user_id AS InspectedByUserId,
                inspection_type AS InspectionType,
                status AS Status,
                inspection_location AS InspectionLocation,
                inspected_on_utc AS InspectedOnUtc,
                completion_percentage AS CompletionPercentage,
                overall_condition_score AS OverallConditionScore,
                has_red_flags AS HasRedFlags,
                summary_notes AS SummaryNotes,
                row_version AS RowVersion,
                created_at_utc AS CreatedAtUtc,
                updated_at_utc AS UpdatedAtUtc
            FROM inspections
            ORDER BY created_at_utc DESC;
            """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(cancellationToken);

        var result = await conn.QueryAsync<InspectionEntity>(
            new CommandDefinition(sql, cancellationToken: cancellationToken));

        return result.ToList();
    }

    public async Task<InspectionEntity?> UpdateAsync(
        InspectionEntity inspection,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE inspections
            SET
                inspection_template_id = @InspectionTemplateId,
                inspected_by_user_id = @InspectedByUserId,
                inspection_type = @InspectionType,
                status = @Status,
                inspection_location = @InspectionLocation,
                inspected_on_utc = @InspectedOnUtc,
                summary_notes = @SummaryNotes,
                row_version = row_version + 1,
                updated_at_utc = @UpdatedAtUtc
            WHERE inspection_id = @InspectionId
              AND row_version = @RowVersion;
            """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(cancellationToken);

        var affected = await conn.ExecuteAsync(new CommandDefinition(
            sql,
            ToParameters(inspection),
            cancellationToken: cancellationToken));

        if (affected == 0)
            return null;

        return await GetByIdAsync(inspection.InspectionId, cancellationToken);
    }

    public async Task<bool> DeleteAsync(
        Guid inspectionId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            DELETE FROM inspections
            WHERE inspection_id = @InspectionId;
            """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(cancellationToken);

        var affected = await conn.ExecuteAsync(new CommandDefinition(
            sql,
            new { InspectionId = inspectionId.ToString() },
            cancellationToken: cancellationToken));

        return affected > 0;
    }

    public async Task<InspectionEntity?> UpdateScoreSummaryAsync(
        Guid inspectionId,
        decimal completionPercentage,
        decimal overallConditionScore,
        bool hasRedFlags,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE inspections
            SET
                completion_percentage = @CompletionPercentage,
                overall_condition_score = @OverallConditionScore,
                has_red_flags = @HasRedFlags,
                updated_at_utc = @UpdatedAtUtc,
                row_version = row_version + 1
            WHERE inspection_id = @InspectionId;
            """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(cancellationToken);

        var affected = await conn.ExecuteAsync(new CommandDefinition(
            sql,
            new
            {
                InspectionId = inspectionId.ToString(),
                CompletionPercentage = completionPercentage,
                OverallConditionScore = overallConditionScore,
                HasRedFlags = hasRedFlags,
                UpdatedAtUtc = DateTime.UtcNow
            },
            cancellationToken: cancellationToken));

        if (affected == 0)
            return null;

        return await GetByIdAsync(inspectionId, cancellationToken);
    }

    public Task SaveScoresAsync(
        Guid inspectionId,
        IReadOnlyList<ConditionScore> scores,
        CancellationToken ct) =>
        new global::ONE_Classics_Nexus.Infrastructure.Repositories.InspectionRepository(_factory)
            .SaveScoresAsync(inspectionId, scores, ct);

    private static object ToParameters(InspectionEntity inspection)
    {
        return new
        {
            InspectionId = inspection.InspectionId.ToString(),
            AppraisalId = inspection.AppraisalId.ToString(),
            inspection.InspectionType,
            inspection.CreatedAtUtc,
            inspection.UpdatedAtUtc
        };
    }
}
