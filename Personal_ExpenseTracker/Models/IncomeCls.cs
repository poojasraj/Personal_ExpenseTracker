using System.ComponentModel.DataAnnotations;

namespace Personal_ExpenseTracker.Models
{
    public class IncomeCls
    {
        public int Income_Id { set; get; }
        public int User_Id { set; get; }
        [Required (ErrorMessage = "Amount should be greater than 0")]
        public decimal Amount { set; get; }
        [Required]
        public string? IncomeSource { set; get; }
        public DateTime IncomeDate { set; get; }
    }
}
