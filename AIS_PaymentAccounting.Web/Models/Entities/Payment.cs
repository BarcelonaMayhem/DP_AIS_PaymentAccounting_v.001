using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIS_PaymentAccounting.Web.Models.Entities
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ContractId { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        [Range(0.01, 1000000)]
        public decimal Amount { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime PaymentDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ConfirmationDate { get; set; }

        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        public PaymentMethod Method { get; set; } = PaymentMethod.Cash;

        public string? ReceiptNumber { get; set; }

        public string? Comment { get; set; }

        public string? ConfirmedBy { get; set; }

        [ForeignKey("ContractId")]
        public virtual Contract? Contract { get; set; }
    }

    public enum PaymentStatus
    {
        Pending = 1,
        Confirmed = 2,
        Rejected = 3,
        Refunded = 4
    }

    public enum PaymentMethod
    {
        Cash = 1,
        BankTransfer = 2,
        Card = 3,
        Online = 4
    }
}