using Application.Command.Meals;
using Application.Result;
using Domain.Dto.Meal;
using Domain.Models.Meals;
using Infrastructure.Base;
using MediatR;

namespace Application.Handler.Meals
{
    public class CreateMealHandler(IDbService dbService) : IRequestHandler<CreateMealCommand, Result<MealEditDto>>
    {
        public async Task<Result<MealEditDto>> Handle(CreateMealCommand request, CancellationToken cancellationToken)
        {

            var meal = new Meal
            {
                Name = request.Meal.Name,
                PreparationTime = request.Meal.PreparationTime,
                ImageUrl = request.Meal.ImageUrl,
                IdGroup = request.Meal.IdGroup,
                Id = request.Meal.Id,
                LongDescription = request.Meal.LongDescription,
                Rating = request.Meal.Rating,
                ShortDescription = request.Meal.ShortDescription
            };
            await dbService.AddAsync(meal);
            return Result<MealEditDto>.Success(request.Meal);

        }
    }

}
