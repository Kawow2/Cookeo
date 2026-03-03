namespace Domain.Dto.Meal;
public class MealInDayFullDto : MealInDayCommonDto
{
    public MealEditDto? MealNoon { get; set; }
    public MealEditDto? MealEvening { get; set; }
}