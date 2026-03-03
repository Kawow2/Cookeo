using Application.Result;
using Domain.Dto.Meal;
using MediatR;

namespace Application.Query.Meals
{
    public record GetMealByIdQuery(int MealId) : IRequest<Result<MealListDto>>;
}
