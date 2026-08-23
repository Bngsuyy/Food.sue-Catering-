using System.ComponentModel.DataAnnotations;

namespace Catering.Web.ViewModels
{
    public class PaymentViewModel
    {
        [Required]
        [StringLength(100)]
        public string CardHolderName { get; set; } = "";

        [Required]
        [CreditCard]
        public string CardNumber { get; set; } = "";

        [Required]
        [StringLength(5)]
        public string ExpirationDate { get; set; } = "";
        // Example: 12/28

        [Required]
        [StringLength(4, MinimumLength = 3)]
        public string Cvv { get; set; } = "";

        public decimal TotalAmount { get; set; }
    }
}