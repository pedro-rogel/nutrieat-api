using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using nutrieat.API.src.models.Product;
using nutrieat.API.src.models.Sales;

namespace nutrieat.API.src.models.SalesItems
{
    public class SalesItemsModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("venda_id")]
        public int SaleId { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("produto_id")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("quantidade")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("preco_unitario")]
        public decimal UnityPrice { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [ForeignKey(nameof(SaleId))]
        public virtual SalesModel SalesModel { get; set; } = new();

        [ForeignKey(nameof(ProductId))]
        public virtual ProductModel ProductModel { get; set; } = new();

    }
}