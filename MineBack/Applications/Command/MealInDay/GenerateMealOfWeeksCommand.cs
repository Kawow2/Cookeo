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
    public record GenerateMealOfWeeksCommand(IList<MealInMinimalDayDto> Dtos, int IdGroup) : IRequest<Result<IList<MealInMinimalDayDto>>>;

}
