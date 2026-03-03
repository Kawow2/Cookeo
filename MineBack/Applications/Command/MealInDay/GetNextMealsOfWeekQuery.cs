using Application.Result;
using Domain.Dto.Meal;
using MediatR;

namespace Application.Command.MealInDay;

public record GetNextMealsOfWeekQuery(int IdGroup) : IRequest<Result<IList<MealInDayFullDto>>>;

