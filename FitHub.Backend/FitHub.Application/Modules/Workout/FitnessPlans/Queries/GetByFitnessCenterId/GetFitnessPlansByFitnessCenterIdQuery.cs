using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Workout.FitnessPlans.Queries.GetByFitnessCenterId
{
    public class GetFitnessPlansByFitnessCenterIdQuery : IRequest<GetFitnessPlansByFitnessCenterIdQueryDto>
    {
        public int FitnessCenterId { get; set; }
    }
    
}
