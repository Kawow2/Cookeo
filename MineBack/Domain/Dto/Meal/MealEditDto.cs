using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Dto.Meal
{
    public record MealEditDto : MealListDto
    {
        public IList<MealPreparationStepDto> PreparationSteps { get; set; } = new List<MealPreparationStepDto>();
    }
}
