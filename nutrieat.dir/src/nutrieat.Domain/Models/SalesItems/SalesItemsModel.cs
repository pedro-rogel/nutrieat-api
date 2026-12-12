
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using nutrieat.dir.src.nutrieat.Domain.Models.Sales;
using nutrieat.dir.src.nutrieat.Domain.Models.Product;


namespace nutrieat.API.src.models.SalesItems
{
    public class SalesItemsModel
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]

        public int SaleId { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]

        public int ProductId { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]

        public int Quantity { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]

        public decimal UnityPrice { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]

        public DateTime CreatedAt { get; set; }


        public virtual SalesModel SalesModel { get; set; } = new();


        public virtual ProductModel ProductModel { get; set; } = new();

    }
}