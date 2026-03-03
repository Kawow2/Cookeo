using Application.Command.Meals;
using Application.Result;
using Domain.Models.Meals;
using Infrastructure.Base;
using MediatR;

namespace Application.Handler.Meals
{
    public class DeleteMealHandler(IDbService dbService) : IRequestHandler<DeleteMealCommand, Result<int>>
    {
        public async Task<Result<int>> Handle(DeleteMealCommand request, CancellationToken cancellationToken)
        {
            return Result<int>.Success(await dbService.RemoveAsync<Meal>(request.MealId));
        }
    }

}
