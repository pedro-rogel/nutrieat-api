using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using nutrieat.API.src.models.Admin;

namespace nutrieat.API.src.models.Canteen
{
    [Table("cantina")]
    public class CanteenModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("nome")]
        public string CanteenName { get; set; } = string.Empty;
        
        public ICollection<AdminModel> Admins { get; set; } = [];
    }
}