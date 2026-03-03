using Application.Query.Meals;
using Application.Result;
using Domain.Dto.Meal;
using Domain.Models.Meals;
using Infrastructure.Base;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace Application.Handler.Meals
{
    public class GetMealByIdHandler(IDbService dbService) : IRequestHandler<GetMealByIdQuery, Result<MealListDto>>
    {
        public async Task<Result<MealListDto>> Handle(GetMealByIdQuery request, CancellationToken cancellationToken)
        {
            var meal = await dbService.Query<Meal>()
                  .Where(x => x.Id == request.MealId)
                  .Select(meal => new MealListDto
                  {
                      Id = meal.Id,
                      Name = meal.Name,
                      LongDescription = meal.LongDescription,
                      ShortDescription = meal.ShortDescription,
                      ImageUrl = meal.ImageUrl,
                      Rating = meal.Rating,
                      PreparationTime = meal.PreparationTime
                  }).FirstOrDefaultAsync();

            if (meal is null)
            {
                return Result<MealListDto>.Failure("Meal not found", Domain.Errors.EErrorCodes.DataNotFound);
            }

            return Result<MealListDto>.Success(meal);
        }


    }
}
