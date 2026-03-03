namespace Domain.Dto.Meal
{
    public record MealListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LongDescription { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int Rating { get; set; }
        public int PreparationTime { get; set; }
        public int IdGroup { get; set; }

    }
}
