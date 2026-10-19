

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nutrieat.API.src.models.Product
{
    [Table("produto")]
    public class ProductModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The Field {0} cant be empty")]
        [Column("nome")]
        public string ProductName { get; set; } = string.Empty;

        [Required(ErrorMessage = "The Field {0} cant be empty")]
        [Column("preco")]
        public decimal ProductPrice { get; set; }
    }
}