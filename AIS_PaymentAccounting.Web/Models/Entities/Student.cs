using System.ComponentModel.DataAnnotations;

namespace AIS_PaymentAccounting.Web.Models.Entities
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "ФИО обязательно")]
        [Display(Name = "ФИО студента")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Группа обязательна")]
        [Display(Name = "Группа")]
        public string GroupName { get; set; }

        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Телефон")]
        public string? Phone { get; set; }

        [Display(Name = "Дата рождения")]
        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        [Display(Name = "Активен")]
        public bool IsActive { get; set; } = true;

        public virtual ICollection<Contract>? Contracts { get; set; }
    }
}