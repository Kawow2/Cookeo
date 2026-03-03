using Application.Command.MealInDay;
using Application.Result;
using Domain.Dto.Meal;
using Domain.Models.Meals;
using Infrastructure.Base;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Handler.MealInDays
{
    public class GenerateMealOfWeeksHandler(IDbService dbService) : IRequestHandler<GenerateMealOfWeeksCommand, Result<IList<MealInMinimalDayDto>>>
    {
        public async Task<Result<IList<MealInMinimalDayDto>>> Handle(GenerateMealOfWeeksCommand request, CancellationToken cancellationToken)
        {

            var allMinimalMealsDto = await dbService.Query<Meal>()
                .Where(meal => meal.IdGroup == request.IdGroup)
                .Select(meal => new MealMinimalDto
                {
                    Name = meal.Name,
                    MealId = meal.Id
                }).ToListAsync();

            var initList = request.Dtos.Count == 0 ? [] : request.Dtos;

            var fullWeek = FillWeekWithEmptyMeals(initList);

            var mealToNotGenerate = fullWeek.Where(meal => meal.IsLock).ToList();
            var mealInDayToGenerate = fullWeek.Except(mealToNotGenerate).ToList();
            foreach (var mealInDayDto in mealInDayToGenerate)
            {
                mealInDayDto.MealEvening = allMinimalMealsDto[new Random().Next(0, allMinimalMealsDto.Count)];
                mealInDayDto.MealNoon = allMinimalMealsDto[new Random().Next(0, allMinimalMealsDto.Count)];
            }

            mealInDayToGenerate.AddRange(mealToNotGenerate);
            return Result<IList<MealInMinimalDayDto>>.Success(mealInDayToGenerate);

        }

        private List<MealInMinimalDayDto> FillWeekWithEmptyMeals(IList<MealInMinimalDayDto> meals)
        {
            //si j'ai rien du tout, il faut quand même que j'envoi la date de la semaine
            //TODO 
            var weekDays = GetWeekDays(meals.FirstOrDefault().Day);
            var missingDays = weekDays.Where(day => !meals.Any(meal => meal.Day == day)).ToList();
            foreach (var missingDay in missingDays)
            {
                meals.Add(new MealInMinimalDayDto
                {
                    Day = missingDay,
                    MealEvening = new MealMinimalDto(),
                    MealNoon = new MealMinimalDto(),
                    IsLock = false

                });
            }
            return meals.ToList();
        }

        public static List<DateTime> GetWeekDays(DateTime startDate)
        {
            // Liste pour stocker les jours de la semaine
            List<DateTime> weekDays = [];

            // Trouver le lundi de la semaine actuelle
            int daysToMonday = ((int)DayOfWeek.Monday - (int)startDate.DayOfWeek + 7) % 7;
            DateTime monday = startDate.AddDays(daysToMonday);

            // Ajouter tous les jours de la semaine (lundi à dimanche) à la liste
            for (int i = 0; i < 7; i++)
            {
                weekDays.Add(monday.AddDays(i));
            }

            return weekDays;
        }

    }
}
