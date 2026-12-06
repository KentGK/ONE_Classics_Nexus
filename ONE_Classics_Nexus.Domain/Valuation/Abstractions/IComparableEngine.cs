<<<<<<< HEAD
﻿using ONE_Classics_Nexus.Domain.Valuation.Models;
using System.Collections.Generic;
=======
using ONE_Classics_Nexus.Domain.Valuation.Models;
>>>>>>> upgrade-to-NET8-1

namespace ONE_Classics_Nexus.Domain.Valuation.Abstractions;

public interface IComparableEngine
{
    IReadOnlyList<AdjustedComparable> AdjustComparables(
        SubjectVehicle subject,
        IReadOnlyList<ComparableSale> comparables,
        decimal subjectConditionIndex0To100);
}
