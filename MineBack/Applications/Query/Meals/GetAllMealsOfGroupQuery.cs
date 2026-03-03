using Application.Result;
using Domain.Dto.Meal;
using MediatR;

namespace Application.Query.Meals
{
    public record GetAllMealsOfGroupQuery(int IdGroup) : IRequest<Result<IList<MealListDto>>>;
}
