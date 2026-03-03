using Application.Query.MealPreparationSteps;
using Application.Result;
using Domain.Dto.Meal;
using Domain.Models.Meals;
using Infrastructure.Base;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Handler.MealPreparationSteps
{
    public class GetPreparationStepsByMealHandler(IDbService dbService) : IRequestHandler<GetPreparationStepsByMealQuery, Result<IList<MealPreparationStepDto>>>
    {
        public async Task<Result<IList<MealPreparationStepDto>>> Handle(GetPreparationStepsByMealQuery request, CancellationToken cancellationToken)
        {
            var steps = await dbService.Query<MealPreparationStep>()
                .Where(step => step.IdMeal == request.IdMeal)
                .Select(step => new MealPreparationStepDto
                {
                    Id = step.Id,
                    Description = step.Description,
                    MealId = step.IdMeal,
                    Meal = new MealMinimalDto
                    {
                        Name = step.Meal.Name,
                        MealId = step.Meal.Id
                    },
                    StepNumber = step.StepNumber
                }).ToListAsync();

            return Result<IList<MealPreparationStepDto>>.Success(steps);
        }
    }
}
