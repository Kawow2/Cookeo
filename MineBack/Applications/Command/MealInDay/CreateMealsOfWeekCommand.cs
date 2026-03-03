using Application.Result;
using Domain.Dto.Meal;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Command.MealInDay
{
    public record CreateMealsOfWeekCommand(IList<MealInMinimalDayDto> MealInDays) : IRequest<Result<IList<MealInMinimalDayDto>>>;
}
