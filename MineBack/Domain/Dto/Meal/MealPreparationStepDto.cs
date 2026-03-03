using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Dto.Meal
{
    public record MealPreparationStepDto
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public int StepNumber { get; set; }
        public MealMinimalDto? Meal { get; set; }
        public int? MealId { get; set;}
    }
}
