using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nutrieat.dir.src.nutrieat.Domain.Models.Client
{

    public class ClientModel
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]

        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]

        public string PersonalDocument { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]

        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
   
        public string Period { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
  
        public string ClassRoom { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
   
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
   
        public string Email { get; set; } = string.Empty;

    }
}