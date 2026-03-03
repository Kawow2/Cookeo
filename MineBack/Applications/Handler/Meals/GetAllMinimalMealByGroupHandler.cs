using Application.Query.Meals;
using Application.Result;
using Domain.Dto.Meal;
using Domain.Models.Meals;
using Infrastructure.Base;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Handler.Meals
{
    public class GetAllMinimalMealByGroupHandler(IDbService dbService) : IRequestHandler<GetAllMinimalMealByGroupQuery, Result<IList<MealMinimalDto>>>
    {
        public async Task<Result<IList<MealMinimalDto>>> Handle(GetAllMinimalMealByGroupQuery request, CancellationToken cancellationToken)
        {
            return Result<IList<MealMinimalDto>>.Success(await dbService.Query<Meal>()
            .Where(x => x.IdGroup == request.IdGroup)
            .Select(meal => new MealMinimalDto
            {
                MealId = meal.Id,
                Name = meal.Name,

            }).ToListAsync());
        }
    }
}
