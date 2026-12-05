using Dapper;
using ONE_Classics_Nexus.Application.Abstractions.Paging;
using ONE_Classics_Nexus.Application.Abstractions.Repositories;
using ONE_Classics_Nexus.Infrastructure.Database;
using AppraisalEntity = ONE_Classics_Nexus.Domain.Entities.Appraisal;

namespace ONE_Classics_Nexus.Infrastructure.Repositories;

public sealed class AppraisalRepository
{
    private readonly MySqlConnectionFactory _factory;

    public AppraisalRepository(MySqlConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<AppraisalEntity> CreateAsync(AppraisalEntity appraisal, CancellationToken ct)
    {
        const string sql = """
            INSERT INTO appraisals
            (
                appraisal_id,
                vehicle_id,
                status,
                created_at_utc,
                updated_at_utc,
                row_version
            )
            VALUES
            (
                @AppraisalId,
                @VehicleId,
                @Status,
                @CreatedAtUtc,
                @UpdatedAtUtc,
                @RowVersion
            );
            """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(ct);

        await conn.ExecuteAsync(new CommandDefinition(
            sql,
            appraisal,
            cancellationToken: ct));

        return appraisal;
    }

    public async Task<AppraisalEntity?> GetByIdAsync(Guid appraisalId, CancellationToken ct)
    {
        const string sql = """
            SELECT
                appraisal_id     AS AppraisalId,
                vehicle_id       AS VehicleId,
                status           AS Status,
                created_at_utc   AS CreatedAtUtc,
                updated_at_utc   AS UpdatedAtUtc,
                row_version      AS RowVersion
            FROM appraisals
            WHERE appraisal_id = @AppraisalId;
            """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(ct);

        return await conn.QuerySingleOrDefaultAsync<AppraisalEntity>(new CommandDefinition(
            sql,
            new { AppraisalId = appraisalId.ToString() },
            cancellationToken: ct));
    }

    public async Task<PagedResult<AppraisalEntity>> BrowseAsync(
        AppraisalBrowseFilter filter,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);

        var page = filter.Page < 1 ? 1 : filter.Page;
        var pageSize = filter.PageSize is < 1 or > 200 ? 25 : filter.PageSize;
        var vehicleFilter = filter.VehicleId.HasValue ? "WHERE vehicle_id = @VehicleId" : string.Empty;
        var parameters = new
        {
            VehicleId = filter.VehicleId?.ToString(),
            PageSize = pageSize,
            Offset = (page - 1) * pageSize
        };

        var countSql = $"SELECT COUNT(*) FROM appraisals {vehicleFilter};";
        var querySql = $"""
            SELECT
                appraisal_id AS AppraisalId,
                vehicle_id AS VehicleId,
                status AS Status,
                created_at_utc AS CreatedAtUtc,
                updated_at_utc AS UpdatedAtUtc,
                row_version AS RowVersion
            FROM appraisals
            {vehicleFilter}
            ORDER BY updated_at_utc DESC
            LIMIT @PageSize OFFSET @Offset;
            """;

        await using var connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);

        var totalCount = await connection.ExecuteScalarAsync<long>(new CommandDefinition(
            countSql,
            parameters,
            cancellationToken: cancellationToken));
        var items = await connection.QueryAsync<AppraisalEntity>(new CommandDefinition(
            querySql,
            parameters,
            cancellationToken: cancellationToken));

        return new PagedResult<AppraisalEntity>(items.ToArray(), page, pageSize, totalCount);
    }

    public async Task<bool> DeleteAsync(Guid appraisalId, CancellationToken cancellationToken)
    {
        const string sql = "DELETE FROM appraisals WHERE appraisal_id = @AppraisalId;";

        await using var connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            sql,
            new { AppraisalId = appraisalId.ToString() },
            cancellationToken: cancellationToken));

        return affected > 0;
    }
}