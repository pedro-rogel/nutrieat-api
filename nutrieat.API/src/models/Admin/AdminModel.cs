
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using nutrieat.API.src.models.Canteen;

namespace nutrieat.API.src.models.Admin
{
    [Table("admin")]
    public class AdminModel
    {
        [Key]
        public int Id { get; set; }

        // [Column("cantina_id")]
        // public int CanteenId { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("nome")]
        public string AdminName { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("cpf")]
        public string AdminDocument { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("email")]
        public string AdminEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("senha")]
        public string AdminPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("celular")]
        public string AdminPhoneNumber { get; set; } = string.Empty;

        // [ForeignKey(nameof(CanteenId))]
        // public virtual CanteenModel CanteenModel { get; set; } = new();
    }
}