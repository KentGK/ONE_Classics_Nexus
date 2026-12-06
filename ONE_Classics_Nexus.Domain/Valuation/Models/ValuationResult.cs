<<<<<<< HEAD
﻿using System.Collections.Generic;

namespace ONE_Classics_Nexus.Domain.Valuation.Models;
=======
namespace ONE_Classics_Nexus.Domain.Valuation.Models;

using System.Collections.Generic;
>>>>>>> upgrade-to-NET8-1

public sealed record ValuationResult(
    ValuationStatus Status,
    decimal FinalValue,
    decimal LowValue,
    decimal HighValue,
    decimal Confidence0To1,
    string EngineVersion,
    string RubricVersion,
    string RulesetVersion,
    IReadOnlyList<ValuationTraceLine> Trace
);
