using Application.Query.MealInDay;
using Application.Result;
using Domain.Dto.Meal;
using Domain.Models.Meals;
using Infrastructure.Base;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Handler.MealInDays
{
    public class GetMealsInWeekHandler(IDbService dbService) : IRequestHandler<GetMealsOfWeekQuery, Result<IList<MealInMinimalDayDto>>>
    {
        async Task<Result<IList<MealInMinimalDayDto>>> IRequestHandler<GetMealsOfWeekQuery, Result<IList<MealInMinimalDayDto>>>.Handle(GetMealsOfWeekQuery request, CancellationToken cancellationToken)
        {
            var endDate = request.Week.AddDays(6);
            var meals = await dbService.Query<MealInDay>()
                .Where(mid => mid.IdGroup == request.IdGroup && mid.Day >= request.Week && mid.Day <= endDate)
                .Select(mid => new MealInMinimalDayDto
                {
                    Id = mid.Id,
                    Day = mid.Day,
                    MealEvening = new MealMinimalDto
                    {
                        Name = mid.MealEvening.Name,
                        MealId = mid.MealEvening.Id,
                    },
                    MealNoon = new MealMinimalDto
                    {
                        Name = mid.MealNoon.Name,
                        MealId = mid.MealNoon.Id,
                    },
                    IsLock = mid.IsLock,
                }).ToListAsync();

            return Result<IList<MealInMinimalDayDto>>.Success(meals);
        }
    }
}
