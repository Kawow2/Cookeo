using Application.Result;
using Domain.Dto.Meal;
using MediatR;

namespace Application.Command.MealPreparationSteps
{
    public record CreateAllStepsOfMealCommand(IList<MealPreparationStepDto> StepsDtos) : IRequest<Result<IList<MealPreparationStepDto>>>;

}
