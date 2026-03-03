using Domain.Base;

namespace Domain.Models.Meals
{
    public class MealPreparationStep : BaseEntity
    {
        public string Description { get; set; } = string.Empty;
        public int StepNumber { get; set; }
        public Meal? Meal { get; set; }
        public int? IdMeal { get; set; }
    }

}
