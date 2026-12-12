
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using nutrieat.dir.src.nutrieat.Domain.Models.Canteen;


namespace nutrieat.dir.src.nutrieat.Domain.Models.Admin
{
    public class AdminModel
    {

        public int Id { get; set; }


        public string UserId { get; set; } = string.Empty;


        public int? CanteenId { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]

        public string AdminName { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]

        public string AdminDocument { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
  
        public string AdminEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
   
        public string AdminPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
          public string AdminPhoneNumber { get; set; } = string.Empty;

    
        public virtual CanteenModel? CanteenModel { get; set; } = null;

    }
}