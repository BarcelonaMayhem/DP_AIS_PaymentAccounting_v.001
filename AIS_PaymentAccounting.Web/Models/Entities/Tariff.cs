using System.ComponentModel.DataAnnotations;

namespace AIS_PaymentAccounting.Web.Models.Entities
{
    public class Tariff
    {
        [Key]
        public int Id { get; set; }
        [Display(Name = "Название тарифа")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Код специальности обязателен")]
        [Display(Name = "Код специальности")]
        public string SpecializationCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Название специальности обязательно")]
        [Display(Name = "Название специальности")]
        public string SpecializationName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Форма обучения обязательна")]
        [Display(Name = "Форма обучения")]
        public string EducationForm { get; set; } = string.Empty; // "очная", "заочная", "очно-заочная"

        [Required(ErrorMessage = "Базовое образование обязательно")]
        [Display(Name = "Базовое образование")]
        public string EducationLevel { get; set; } = string.Empty; // "9 классов", "11 классов"

        [Display(Name = "Срок обучения (лет)")]
        public decimal DurationYears { get; set; } = 0;

        [Display(Name = "Семестр")]
        public int Semester { get; set; } = 1;

        [Required]
        [Display(Name = "Цена за семестр")]
        [DataType(DataType.Currency)]
        public decimal SemesterPrice { get; set; }

        [Display(Name = "Общая стоимость")]
        [DataType(DataType.Currency)]
        public decimal TotalPrice { get; set; }

        [Display(Name = "Первый платёж")]
        [DataType(DataType.Currency)]
        public decimal PaymentPeriod1 { get; set; }

        [Display(Name = "Срок первого платежа")]
        public string? PaymentPeriod1DueDate { get; set; }

        [Display(Name = "Второй платёж")]
        [DataType(DataType.Currency)]
        public decimal PaymentPeriod2 { get; set; }

        [Display(Name = "Срок второго платежа")]
        public string? PaymentPeriod2DueDate { get; set; }

        [Display(Name = "Третий платёж")]
        [DataType(DataType.Currency)]
        public decimal PaymentPeriod3 { get; set; }

        [Display(Name = "Срок третьего платежа")]
        public string? PaymentPeriod3DueDate { get; set; }

        [Display(Name = "Четвёртый платёж")]
        [DataType(DataType.Currency)]
        public decimal PaymentPeriod4 { get; set; }

        [Display(Name = "Срок четвёртого платежа")]
        public string? PaymentPeriod4DueDate { get; set; }

        [Display(Name = "Процент пени (в день)")]
        [Range(0, 100)]
        public decimal PenaltyPercent { get; set; } = 0.1m;

        [Display(Name = "Активен")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Описание")]
        public string? Description { get; set; }
    }
}