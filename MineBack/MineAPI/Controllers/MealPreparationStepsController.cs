using Application.Command.MealPreparationSteps;
using Application.Query.MealPreparationSteps;
using Application.Result;
using Domain.Dto.Meal;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MineAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MealPreparationStepsController(IMediator mediator) : ControllerBase
    {

        [HttpGet]
        [Route("/{mealId}")]
        public async Task<Result<IList<MealPreparationStepDto>>> GetPreparationStepsByMealIdAsync(int mealId)
        {
            return await mediator.Send(new GetPreparationStepsByMealQuery(mealId));
        }

        [HttpPost]
        [Route("addAll")]
        public async Task<Result<IList<MealPreparationStepDto>>> CreateAllStepsOfMealAsync(IList<MealPreparationStepDto> mealPreparationStepDtos)
        {
            return await mediator.Send(new CreateAllStepsOfMealCommand(mealPreparationStepDtos));
        }

        [HttpDelete]
        public async Task<Result<int>> DeleteAllPreparationStepOfMealAsync(int mealId)
        {
            return await mediator.Send(new DeleteAllStepsOfMealCommand(mealId));
        }

        [HttpPost]
        [Route("addOne")]
        public async Task<Result<MealPreparationStepDto>> CreateOnePreparationStepOfMealAsync(MealPreparationStepDto mealPreparationStepDto)
        {
            return await mediator.Send(new CreateOneStepOfMealCommand(mealPreparationStepDto));
        }
    }
}
