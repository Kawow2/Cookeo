using Application.Command.MealPreparationSteps;
using Application.Result;
using Domain.Dto.Meal;
using Domain.Mappers.MealPreparationsSteps;
using Infrastructure.Base;
using MediatR;

namespace Application.Handler.MealPreparationSteps
{
    public class CreateOneStepOfMealHandler(IDbService dbService) : IRequestHandler<CreateOneStepOfMealCommand, Result<MealPreparationStepDto>>
    {
        public async Task<Result<MealPreparationStepDto>> Handle(CreateOneStepOfMealCommand request, CancellationToken cancellationToken)
        {
            await dbService.AddAsync(MealPreparationStepsMapper.ToModel(request.StepDto));
            return Result<MealPreparationStepDto>.Success(request.StepDto);
        }
    }
}
