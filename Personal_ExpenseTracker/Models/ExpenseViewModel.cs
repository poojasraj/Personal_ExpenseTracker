using System.ComponentModel.DataAnnotations;

namespace Personal_ExpenseTracker.Models
{
    public class ExpenseViewModel
    {
        //Initialize the properties to prevent null reference issues
        public ExpenseCls Expense { set; get; } = new ExpenseCls();
        public List<Category> CategoryList { set; get; } = new();
    }
}
