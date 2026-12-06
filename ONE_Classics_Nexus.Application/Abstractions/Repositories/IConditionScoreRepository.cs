<<<<<<< HEAD
﻿using ONE_Classics_Nexus.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;
=======
using ONE_Classics_Nexus.Domain.Entities;
>>>>>>> upgrade-to-NET8-1

namespace ONE_Classics_Nexus.Application.Abstractions.Repositories;

public interface IConditionScoreRepository
{
    Task<IReadOnlyList<ConditionScore>> GetByInspectionIdAsync(
        Guid inspectionId,
        CancellationToken cancellationToken = default);

    Task ReplaceScoresAsync(
        Guid inspectionId,
        IReadOnlyList<ConditionScore> scores,
        CancellationToken cancellationToken = default);
}
