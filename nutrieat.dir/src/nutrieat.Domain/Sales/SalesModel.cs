using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using nutrieat.API.src.models.Client;

namespace nutrieat.API.src.models.Sales
{
    public class SalesModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("cliente_id")]
        public int ClientId { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("data_venda")]
        public DateOnly SaleDate { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("valor_total")]
        public decimal TotalValue { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column(name: "status_pagamento", TypeName = "paidstatus")]
        public StatusPaidEnum StatusPaid { get; set; } = StatusPaidEnum.PENDING;

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [Column(name: "forma_pagamentos", TypeName = "payment-method")]
        public PaymentMethodEnum PaymentMethod { get; set; }


        [ForeignKey(nameof(ClientId))]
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