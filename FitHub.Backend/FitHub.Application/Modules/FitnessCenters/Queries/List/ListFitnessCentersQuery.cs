using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.FitnessCenters.Queries.List
{
    public class ListFitnessCentersQuery : BasePagedQuery<ListFitnessCentersQueryDto>
    {
        /// <summary>Free-text match over name and location.</summary>
        public string? Search { get; init; }

        /// <summary>Match on center name only.</summary>
        public string? Name { get; init; }

        /// <summary>Match on location / city.</summary>
        public string? Location { get; init; }

        /// <summary>Lower bound (inclusive) on capacity.</summary>
        public int? MinCapacity { get; init; }

        /// <summary>Upper bound (inclusive) on capacity.</summary>
        public int? MaxCapacity { get; init; }

        /// <summary>Filter by operating status; null returns both.</summary>
        public bool? IsActive { get; init; }
    }
}
