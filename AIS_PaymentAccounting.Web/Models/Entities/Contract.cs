using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIS_PaymentAccounting.Web.Models.Entities
{
    public class Contract
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Номер договора")]
        public string? ContractNumber { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int TariffId { get; set; }

        [Required]
        [Display(Name = "Дата начала")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "Дата окончания")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Display(Name = "Дата последнего платежа")]
        [DataType(DataType.Date)]
        public DateTime? LastPaymentDate { get; set; }

        [Display(Name = "Статус")]
        public ContractStatus Status { get; set; } = ContractStatus.Active;

        [Display(Name = "Примечание")]
        public string? Notes { get; set; }

        [ForeignKey("StudentId")]
        public virtual Student? Student { get; set; }

        [ForeignKey("TariffId")]
        public virtual Tariff? Tariff { get; set; }

        public virtual ICollection<Payment>? Payments { get; set; }
    }

    public enum ContractStatus
    {
        Active = 1,
        Suspended = 2,
        Completed = 3,
        Terminated = 4
    }
}