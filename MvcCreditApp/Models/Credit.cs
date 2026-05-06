using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace MvcCreditApp.Models
{
    public class Credit
    {
        // ID кредита
        public virtual int CreditId { get; set; }

        // Название
        [DisplayName("Название программы")]
        [Required(ErrorMessage = "Введите название программы")]
        public virtual string Head { get; set; }

        // Период, на который выдается кредит
        [DisplayName("Период кредитования (лет)")]
        [Required(ErrorMessage = "Укажите период")]
        public virtual int Period { get; set; }

        // Максимальная сумма кредита
        [DisplayName("Максимальная сумма")]
        [Required(ErrorMessage = "Введите сумму")]
        public virtual int Sum { get; set; }

        // Процентная ставка
        [DisplayName("Процентная ставка")]
        [Required(ErrorMessage = "Укажите процентную ставку")]
        public virtual int Procent { get; set; }
    }
}
