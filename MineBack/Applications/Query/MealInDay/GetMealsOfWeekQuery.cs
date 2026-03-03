using Application.Result;
using Domain.Dto.Meal;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Query.MealInDay
{
    public record GetMealsOfWeekQuery(DateTime Week, int IdGroup) : IRequest<Result<IList<MealInMinimalDayDto>>>;


}
