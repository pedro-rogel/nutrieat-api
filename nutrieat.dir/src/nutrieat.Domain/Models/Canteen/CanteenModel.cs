using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using nutrieat.dir.src.nutrieat.Domain.Models.Admin;


namespace nutrieat.dir.src.nutrieat.Domain.Models.Canteen
{

    public class CanteenModel
    {
   
        public int Id { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
   
        public string CanteenName { get; set; } = string.Empty;
        
        public ICollection<AdminModel> Admins { get; set; } = [];
    }
}