namespace Personal_ExpenseTracker.Models
{
    public class ExpenseListCls
    {
        public int Expense_Id { set; get; }
        public decimal Amount { set; get; }
        public string? CategoryName { set; get; }
        public string? Description { set; get; }
        public DateTime ExpenseDate { set; get; }
    }
}
