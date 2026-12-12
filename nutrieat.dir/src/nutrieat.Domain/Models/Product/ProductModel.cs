

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nutrieat.dir.src.nutrieat.Domain.Models.Product
{

    public class ProductModel
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "The Field {0} cant be empty")]

        public string ProductName { get; set; } = string.Empty;

        [Required(ErrorMessage = "The Field {0} cant be empty")]

        public decimal ProductPrice { get; set; }
    }
}