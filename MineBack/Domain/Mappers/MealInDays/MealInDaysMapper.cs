using Domain.Dto.Meal;
using Domain.Models.Meals;

namespace Domain.Mappers.MealInDays
{
    public class MealInDaysMapper
    {
        public static MealInDay ToModel(MealInMinimalDayDto dto) => new MealInDay
        {
            Id = dto.Id,
            Day = dto.Day,
            MealEvening = new Meal
            {
                Id = dto.MealEvening?.MealId ?? 0,
                Name = dto.MealEvening?.Name ?? "",
                IdGroup = dto.IdGroup,
            },
            MealNoon = new Meal
            {
                Id = dto.MealNoon?.MealId ?? 0,
                Name = dto.MealNoon?.Name ?? "",
                IdGroup = dto.IdGroup,
            },
            IsLock = dto.IsLock,
            IdGroup = dto.IdGroup
        };
    }
}
