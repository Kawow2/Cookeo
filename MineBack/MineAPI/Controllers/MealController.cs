using Application.Command.Meals;
using Application.Query.Meals;
using Application.Result;
using Domain.Dto.Meal;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace MineAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class MealController(IMediator mediator) : ControllerBase
    {

        [HttpGet]
        [Route("all")]
        public async Task<Result<IList<MealListDto>>> GetAllMealsAsync([FromHeader] int idGroup)
        {
            return await mediator.Send(new GetAllMealsOfGroupQuery(idGroup));
        }

        [HttpPost]
        public async Task<Result<MealEditDto>> PostMealAsync(MealEditDto meal)
        {
            return await mediator.Send(new CreateMealCommand(meal));
        }

        [HttpPut]
        public async Task<Result<MealEditDto>> UpdateMeal(MealEditDto meal)
        {
            return await mediator.Send(new UpdateMealCommand(meal));
        }

        [HttpDelete]
        [Route("{mealId}")]
        public async Task<Result<int>> DeleteMealAsync(int mealId)
        {
            return await mediator.Send(new DeleteMealCommand(mealId));
        }

        [HttpGet]
        [Route("{mealId}")]
        public async Task<Result<MealListDto>> GetOneMealAsync(int mealId)
        {
            return await mediator.Send(new GetMealByIdQuery(mealId));
        }

        [HttpGet]
        [Route("minimal")]
        public async Task<Result<IList<MealMinimalDto>>> GetMinimalMealsListAsync([FromHeader] int idGroup)
        {
            return await mediator.Send(new GetAllMinimalMealByGroupQuery(idGroup));
        }
    }
}
