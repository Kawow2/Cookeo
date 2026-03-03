using Domain.Base;
using Domain.Models.Groups;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class User : BaseEntity
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public Group Group { get; set; }
        [ForeignKey("IdGroup")]
        public int IdGroup { get; set; }

    }
}
