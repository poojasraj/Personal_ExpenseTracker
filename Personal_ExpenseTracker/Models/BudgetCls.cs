namespace Personal_ExpenseTracker.Models
{
    public class BudgetCls
    {
        public int Budget_Id { set; get; }
        public int User_Id { set; get; }
        public int Category_Id { set; get; }
        public decimal BudgetAmount { set; get; }
        public int Month { set; get; }
        public int Year { set; get; }
    }
}
