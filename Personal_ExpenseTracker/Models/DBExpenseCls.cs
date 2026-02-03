using System.Data;
using System.Data.SqlClient;

namespace Personal_ExpenseTracker.Models
{
    public class DBExpenseCls
    {
        SqlConnection con = new SqlConnection(@"server=DESKTOP-TOS0I44\SQLEXPRESS;database=ExpenseTracker;Integrated Security=true");

        public string InsertExpense(ExpenseCls expense)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_ExpenseInsert", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@uid", expense.User_Id);
                cmd.Parameters.AddWithValue("@cid", expense.Category_Id);
                cmd.Parameters.AddWithValue("@amt", expense.Amount);
                cmd.Parameters.AddWithValue("@desc", expense.Description);
                cmd.Parameters.AddWithValue("@ExpDate", expense.ExpenseDate);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("Inserted Successfully");
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return ex.Message.ToString();
            }
        }

        public List<Category> GetCategoriesbyUser(int userid)
        {
            List<Category> list = new List<Category>();

            SqlCommand cmd = new SqlCommand("sp_GetCategoryList", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@uid", userid);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while(dr.Read())
            {
                list.Add(new Category
                {
                    Category_Id = Convert.ToInt32(dr["Category_Id"]),
                    CategoryName = dr["CategoryName"].ToString()
                });

            }
            con.Close();
            return list;
        }

        public List<ExpenseListCls> GetExpensesbyUser(int userid)
        {
            List<ExpenseListCls> list = new List<ExpenseListCls>();

            SqlCommand cmd = new SqlCommand("Get_ExpensebyUser", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@userid", userid);
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            while(sdr.Read())
            {
                var exp = new ExpenseListCls
                {
                    Expense_Id = Convert.ToInt32(sdr["Expense_Id"]),
                    Amount = Convert.ToDecimal(sdr["Amount"]),
                    CategoryName = sdr["CategoryName"].ToString(),
                    Description = sdr["Description"].ToString(),
                    ExpenseDate = Convert.ToDateTime(sdr["ExpenseDate"])
                };
                list.Add(exp);
            }
            con.Close();
            return list;
        }
        public void DeleteExpense(int expenseId)
        {
            SqlCommand cmd = new SqlCommand("sp_DeleteExpense", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@expId", expenseId);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public ExpenseCls? GetExpense(int expenseId)
        {
            ExpenseCls? expense = null;//if no row is found return null

            SqlCommand cmd = new SqlCommand("Get_ExpensebyId", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@expId", expenseId);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                expense = new ExpenseCls()
                {
                    Expense_Id = Convert.ToInt32(dr["Expense_Id"]),
                    Category_Id = Convert.ToInt32(dr["Category_Id"]),
                    Amount = Convert.ToDecimal(dr["Amount"]),
                    Description = dr["Description"].ToString(),
                    ExpenseDate = Convert.ToDateTime(dr["ExpenseDate"])

                };
            }
            con.Close();
            return expense;
        }

        public string UpdateExpense(ExpenseCls expense)
        {
            SqlCommand cmd = new SqlCommand("sp_UpdateExpense", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@expId", expense.Expense_Id);
            cmd.Parameters.AddWithValue("@catid", expense.Category_Id);
            cmd.Parameters.AddWithValue("amt", expense.Amount);
            cmd.Parameters.AddWithValue("@desc", expense.Description);
            cmd.Parameters.AddWithValue("@expDate", expense.ExpenseDate);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            return ("Updated Successfully");
        }

    }
}
