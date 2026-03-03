using Application.Result;
using Domain.Dto.Meal;
using MediatR;

namespace Application.Query.Meals
{
    public record GetAllMinimalMealByGroupQuery(int IdGroup) : IRequest<Result<IList<MealMinimalDto>>>;
}
