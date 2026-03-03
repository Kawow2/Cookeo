using Application.Command.MealInDay;
using Application.Query.MealInDay;
using Application.Result;
using Domain.Dto.Meal;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MineAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class MealInDayController(IMediator mediator) : ControllerBase
    {

        [HttpGet]
        [Route("week/{startDate}")]
        public async Task<Result<IList<MealInMinimalDayDto>>> GetMealsOfWeek([FromHeader] int idGroup, DateTime startDate)
        {
            return await mediator.Send(new GetMealsOfWeekQuery(startDate, idGroup));
        }

        [HttpPost]
        public async Task<Result<IList<MealInMinimalDayDto>>> SaveMealsOfWeek(IList<MealInMinimalDayDto> mealInDayDtos)
        {
            return await mediator.Send(new CreateMealsOfWeekCommand(mealInDayDtos));
        }

        [HttpPost]
        [Route("generate")]
        public async Task<Result<IList<MealInMinimalDayDto>>> GenerateMealsOfWeek(IList<MealInMinimalDayDto> mealInDayDtos, int idGroup)
        {
            return await mediator.Send(new GenerateMealOfWeeksCommand(mealInDayDtos, idGroup));
        }

        [HttpGet]
        [Route("getNextMealsOfWeek")]
        public async Task<Result<IList<MealInDayFullDto>>> GetNextMealsOfWeek([FromHeader] int idGroup)
        {

            return await mediator.Send(new GetNextMealsOfWeekQuery(idGroup));

        }


    }
}
