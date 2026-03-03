using Application.Result;
using MediatR;

namespace Application.Command.MealPreparationSteps
{
    public record DeleteAllStepsOfMealCommand(int IdMeal) : IRequest<Result<int>>;

}
