using Domain.Dto.Meal;
using Domain.Models.Meals;

namespace Domain.Mappers.MealPreparationsSteps
{
    public class MealPreparationStepsMapper
    {

        public static MealPreparationStepDto ToDto(MealPreparationStep mealPreparationStep) => new()
        {
            Id = mealPreparationStep.Id,
            Description = mealPreparationStep.Description,
            Meal = new MealMinimalDto
            {
                MealId = mealPreparationStep.IdMeal
            },
            StepNumber = mealPreparationStep.StepNumber,
            MealId = mealPreparationStep.IdMeal

        };

        public static MealPreparationStep ToModel(MealPreparationStepDto mealPreparationStepDto) => new()
        {
            Id = mealPreparationStepDto.Id,
            Description = mealPreparationStepDto.Description,
            IdMeal = mealPreparationStepDto.MealId,
        };

    }
}
