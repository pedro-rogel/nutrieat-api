using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using nutrieat.dir.src.nutrieat.Domain.Models.Client;


namespace nutrieat.dir.src.nutrieat.Domain.Models.Sales
{
    public class SalesModel
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]

        public int ClientId { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]

        public DateOnly SaleDate { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]

        public decimal TotalValue { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
       
        public StatusPaidEnum StatusPaid { get; set; } = StatusPaidEnum.PENDING;

        [Required(ErrorMessage = "The field {0} cant be empty")]
        
        public DateTime CreatedAt { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
        
        public DateTime UpdatedAt { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
        
        public PaymentMethodEnum PaymentMethod { get; set; }


        
        public virtual ClientModel Client { get; set; } = new();




    }

    public enum PaymentMethodEnum
    {
        CREDIT,
        DEBIT,
        PIX,
        MONEY
    }
    public enum StatusPaidEnum
    {
        PAID,
        PENDING,
        CANCELED
    }
}