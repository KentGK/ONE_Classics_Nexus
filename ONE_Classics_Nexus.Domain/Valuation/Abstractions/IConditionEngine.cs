<<<<<<< HEAD
﻿using ONE_Classics_Nexus.Domain.Valuation.Models;
=======
using ONE_Classics_Nexus.Domain.Valuation.Models;
>>>>>>> upgrade-to-NET8-1
using System.Collections.Generic;

namespace ONE_Classics_Nexus.Domain.Valuation.Abstractions;

public interface IConditionEngine
{
    decimal CalculateConditionIndex0To100(IReadOnlyList<ConditionScore> scores);
}
