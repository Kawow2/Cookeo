using Domain.Base;
using Domain.Models.Groups;
using System.ComponentModel.DataAnnotations.Schema;


namespace Domain.Models.Meals
{
    public class Meal : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string LongDescription { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        /// <summary>
        /// Rating out of ten 
        /// </summary>
        public int Rating { get; set; }
        /// <summary>
        /// Preparation time in minutes
        /// </summary>
        public int PreparationTime { get; set; }
        public List<MealPreparationStep> PreparationSteps { get; set; } = [];
        public Group Group { get; set; }
        [ForeignKey("IdGroup")]
        public int IdGroup { get; set; }

    }
}
