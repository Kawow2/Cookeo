using Application.Command.MealInDay;
using Application.Result;
using Domain.Dto.Meal;
using Domain.Mappers.MealInDays;
using Domain.Models.Meals;
using Infrastructure.Base;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Handler.MealInDays
{
    public class CreateMealsOfWeekHandler(IDbService dbService) : IRequestHandler<CreateMealsOfWeekCommand, Result<IList<MealInMinimalDayDto>>>
    {

        async Task<Result<IList<MealInMinimalDayDto>>> IRequestHandler<CreateMealsOfWeekCommand, Result<IList<MealInMinimalDayDto>>>.Handle(CreateMealsOfWeekCommand request, CancellationToken cancellationToken)
        {
            if (!request.MealInDays.Any())
            {
                return Result<IList<MealInMinimalDayDto>>.Failure("No meals to save", Domain.Errors.EErrorCodes.BadRequest);
            }

            var dates = request.MealInDays.Select(x => x.Day).Distinct().ToList();

            // Obtenir les repas déjà existants pour ces dates
            var existingMeals = await dbService.Query<MealInDay>()
                .Where(x => dates.Contains(x.Day))
                .ToListAsync();

            // Séparer les repas à mettre à jour de ceux à créer
            var toUpdate = request.MealInDays.Where(x => existingMeals.Any(e => e.Day == x.Day)).ToList();
            var toCreate = request.MealInDays.Except(toUpdate).ToList();

            await dbService.UpdateRangeAsync(toUpdate.Select(MealInDaysMapper.ToModel).ToList());
            await dbService.AddRangeAsync(toCreate.Select(MealInDaysMapper.ToModel).ToList());

            return Result<IList<MealInMinimalDayDto>>.Success(request.MealInDays);

        }
    }
}
