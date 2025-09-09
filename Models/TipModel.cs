using System.ComponentModel.DataAnnotations;

namespace TipCalc.Models
{
    public class TipModel
    {
        [Required(ErrorMessage = "Please enter a monthly investment.")]
        [Range(1, 500, ErrorMessage =
               "Monthly investment amount must be between 1 and 500.")]
        public decimal? BillAmount { get; set; }

        [Required(ErrorMessage = "Please enter a yearly interest rate.")]
        [Range(0.1, 10.0, ErrorMessage =
               "Yearly interest rate must be between 0.1 and 10.0.")]
        public decimal? TipRate { get; set; }



        public decimal? CalculateTip()
        {

            return BillAmount * (TipRate / 100);
        }
    }
}