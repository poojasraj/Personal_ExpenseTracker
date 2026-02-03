using System.Data;
using System.Data.SqlClient;

namespace Personal_ExpenseTracker.Models
{
    public class DBInsertCls
    {
        SqlConnection con = new SqlConnection(@"server=DESKTOP-TOS0I44\SQLEXPRESS;database=ExpenseTracker;Integrated Security=true");

        public string InsertCategory(Category catcls)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_CategoryInsert", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@uid", catcls.User_Id);
                cmd.Parameters.AddWithValue("@cname", catcls.CategoryName);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("Inserted Successfully");
            }
            catch(Exception ex)
            {
                if(con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return ex.Message.ToString();
            }
        }
        public string InsertIncome(IncomeCls income)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_IncomeInsert", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@uid", income.User_Id);
                cmd.Parameters.AddWithValue("@amt", income.Amount);
                cmd.Parameters.AddWithValue("@IncSource", income.IncomeSource);
                cmd.Parameters.AddWithValue("@IncDate", income.IncomeDate);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("Inserted Successfully");
            }
            catch (Exception ex)
            {
                if(con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return ex.Message.ToString();
            }
        }
        
                
    }
}
