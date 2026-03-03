using Application.Result;
using Domain.Dto.Meal;
using MediatR;

namespace Application.Query.MealPreparationSteps
{
    public record GetPreparationStepsByMealQuery(int IdMeal) : IRequest<Result<IList<MealPreparationStepDto>>>;
}
