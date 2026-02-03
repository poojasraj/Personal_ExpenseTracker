using System.ComponentModel.DataAnnotations;

namespace Personal_ExpenseTracker.Models
{
    public class ExpenseCls
    {
        public int Expense_Id { set; get; }
        public int User_Id { set; get; }
        [Required (ErrorMessage = "Select Category")]
        public int? Category_Id { set; get; }
        [Required (ErrorMessage = "Enter the amount")]
        public decimal? Amount { set; get; }
        [Required]
        public string Description { set; get; } = string.Empty;
        [Required]
        [DataType(DataType.Date)]
        public DateTime? ExpenseDate { set; get; }
    }
}
