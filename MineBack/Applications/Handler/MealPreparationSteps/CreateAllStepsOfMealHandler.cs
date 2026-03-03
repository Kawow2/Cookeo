using Application.Command.MealPreparationSteps;
using Application.Result;
using Domain.Dto.Meal;
using Domain.Mappers.MealPreparationsSteps;
using Domain.Models.Meals;
using Infrastructure.Base;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Handler.MealPreparationSteps
{
    public class CreateAllStepsOfMealHandler(IDbService dbService) : IRequestHandler<CreateAllStepsOfMealCommand, Result<IList<MealPreparationStepDto>>>
    {
        public async Task<Result<IList<MealPreparationStepDto>>> Handle(CreateAllStepsOfMealCommand request, CancellationToken cancellationToken)
        {
            if (request.StepsDtos.Any())
                return Result<IList<MealPreparationStepDto>>.Failure("No steps to save", Domain.Errors.EErrorCodes.BadRequest);

            var idMeal = request.StepsDtos.First().MealId ?? 0;

            var existingSTeps = await dbService.Query<MealPreparationStep>()
                .Where(x => x.IdMeal == idMeal)
                .ToListAsync();

            await dbService.RemoveRangeAsync(existingSTeps);

            await dbService.AddRangeAsync(request.StepsDtos.Select(MealPreparationStepsMapper.ToModel).ToList());

            return Result<IList<MealPreparationStepDto>>.Success(request.StepsDtos);


        }
    }
}
