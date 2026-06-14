using ONE_Classics_Nexus.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ONE_Classics_Nexus.Application.Abstractions.Repositories;

public interface IAppraisalRepository
{
    Task<Appraisal> InsertAsync(
            Appraisal appraisal,
            CancellationToken cancellationToken = default);
    Task<Appraisal> CreateAsync(
        Appraisal appraisal, 
        CancellationToken ct);
    Task<Appraisal?> UpdateAsync(
        Appraisal appraisal,
        CancellationToken cancellationToken = default);
    Task<Appraisal?> GetByIdAsync(
        Guid appraisalId, 
        CancellationToken ct);
}