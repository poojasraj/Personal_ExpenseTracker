namespace Personal_ExpenseTracker.Models
{
    public class DisplayCls
    {
        public decimal TotalIncome { set; get; }
        public decimal TotalExpense { set; get; }
        public decimal Balance => TotalIncome - TotalExpense;
    }
}
