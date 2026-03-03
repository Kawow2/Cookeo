using Application.Command.MealPreparationSteps;
using Application.Result;
using Domain.Models.Meals;
using Infrastructure.Base;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Handler.MealPreparationSteps
{
    public class DeleteAllStepsOfMealHandler(IDbService dbService) : IRequestHandler<DeleteAllStepsOfMealCommand, Result<int>>
    {
        public async Task<Result<int>> Handle(DeleteAllStepsOfMealCommand request, CancellationToken cancellationToken)
        {
            var list = await dbService.Query<MealPreparationStep>()
                .Where(x => x.IdMeal == request.IdMeal).ToListAsync();

            await dbService.RemoveRangeAsync(list);

            return Result<int>.Success(request.IdMeal);

        }
    }
}
