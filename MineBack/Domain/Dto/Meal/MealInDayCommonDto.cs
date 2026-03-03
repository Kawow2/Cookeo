namespace Domain.Dto.Meal
{
    public class MealInDayCommonDto
    {
        public int Id { get; set; }
        public DateTime Day { get; set; }
        public bool IsLock { get; set; }
        public int IdGroup { get; set; }

    }

}