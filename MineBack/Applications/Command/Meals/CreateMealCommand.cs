using Application.Result;
using Domain.Dto.Meal;
using MediatR;

namespace Application.Command.Meals
{
    public record CreateMealCommand(MealEditDto Meal) : IRequest<Result<MealEditDto>>;
}
