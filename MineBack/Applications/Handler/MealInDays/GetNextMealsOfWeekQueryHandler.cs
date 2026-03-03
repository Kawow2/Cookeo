using Application.Command.MealInDay;
using Application.Result;
using Domain.Dto.Meal;
using Domain.Models.Meals;
using Infrastructure.Base;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Handler.MealInDays;

public class GetNextMealsOfWeekQueryHandler(IDbService dbService) : IRequestHandler<GetNextMealsOfWeekQuery, Result<IList<MealInDayFullDto>>>
{
    public async Task<Result<IList<MealInDayFullDto>>> Handle(GetNextMealsOfWeekQuery request, CancellationToken cancellationToken)
    {


        var list = await dbService.Query<MealInDay>()
            .Where(x => x.IdGroup == request.IdGroup)
            .Where(x => x.Day >= DateTime.Now)
            .OrderBy(x => x.Day)
            // On prends 14 car 2 repas par jour 
            .Take(7)
            .Select(x => new MealInDayFullDto
            {
                Id = x.Id,
                Day = x.Day,
                IdGroup = x.IdGroup,
                MealEvening = new MealEditDto
                {
                    Id = x.MealEvening.Id,
                    Name = x.MealEvening.Name,
                    Rating = x.MealEvening.Rating,
                    PreparationTime = x.MealEvening.PreparationTime,
                    ImageUrl = x.MealEvening.ImageUrl,
                },
                MealNoon = new MealEditDto
                {
                    Id = x.MealNoon.Id,
                    Name = x.MealNoon.Name,
                    Rating = x.MealNoon.Rating,
                    PreparationTime = x.MealNoon.PreparationTime,
                    ImageUrl = x.MealNoon.ImageUrl,
                }
            }).ToListAsync(CancellationToken.None);

        return Result<IList<MealInDayFullDto>>.Success(list);

    }
}
