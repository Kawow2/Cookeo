using Domain.Base;
using Domain.Models.Meals;

namespace Domain.Models.Groups
{
    public class Group : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public ICollection<User> Users { get; set; } = [];
        public ICollection<Meal> Meals { get; set; } = [];
        public ICollection<MealInDay> MealInDays { get; set; } = [];


    }
}
