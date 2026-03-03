using Domain.Base;
using Domain.Models.Groups;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Domain.Models.Meals
{
    public class MealInDay : BaseEntity
    {
        [Key]
        public DateTime Day { get; set; }
        [ForeignKey("MealEveningId")]
        public int? MealEveningId { get; set; }
        public Meal? MealEvening { get; set; }

        [ForeignKey("MealNoonId")]
        public int? MealNoonId { get; set; }
        public Meal? MealNoon { get; set; }
        public bool IsLock { get; set; }
        public Group Group { get; set; }
        [ForeignKey("IdGroup")]
        public int IdGroup { get; set; }
    }
}
