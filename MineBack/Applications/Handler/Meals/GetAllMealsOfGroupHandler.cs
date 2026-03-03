using Application.Query.Meals;
using Application.Result;
using Domain.Dto.Meal;
using Domain.Models.Meals;
using Infrastructure.Base;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace Application.Handler.Meals
{
    public class GetAllMealsOfGroupHandler(IDbService dbService) : IRequestHandler<GetAllMealsOfGroupQuery, Result<IList<MealListDto>>>
    {
        async Task<Result<IList<MealListDto>>> IRequestHandler<GetAllMealsOfGroupQuery, Result<IList<MealListDto>>>.Handle(GetAllMealsOfGroupQuery request, CancellationToken cancellationToken)
        {
            var mealsList = await dbService.Query<Meal>()
                .Where(x => x.IdGroup == request.IdGroup)
                .Select(meal => new MealListDto
                {
                    Id = meal.Id,
                    Name = meal.Name,
                    LongDescription = meal.LongDescription,
                    ShortDescription = meal.ShortDescription,
                    ImageUrl = meal.ImageUrl,
                    Rating = meal.Rating,
                    PreparationTime = meal.PreparationTime
                }).ToListAsync();
            return Result<IList<MealListDto>>.Success(mealsList);

        }
    }
}
