namespace Domain.Dto.Meal
{
    public class MealInMinimalDayDto : MealInDayCommonDto
    {
        public MealMinimalDto? MealNoon { get; set; }
        public MealMinimalDto? MealEvening { get; set; }

    }
}
