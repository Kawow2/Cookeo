using Application.Result;
using Domain.Dto.Meal;
using MediatR;

namespace Application.Command.MealPreparationSteps
{
    public record CreateOneStepOfMealCommand(MealPreparationStepDto StepDto) : IRequest<Result<MealPreparationStepDto>>;

}
