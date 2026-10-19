using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nutrieat.API.src.models.Client
{
    [Table("clientes")]
    public class ClientModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("nome")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("cpf")]
        public string PersonalDocument { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("data_nascimento")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("turno")]
        public string Period { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("sala")]
        public string ClassRoom { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("numero")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("email")]
        public string Email { get; set; } = string.Empty;

    }
}