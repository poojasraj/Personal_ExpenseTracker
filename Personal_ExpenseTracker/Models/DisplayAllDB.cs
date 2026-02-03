using System.Data;
using System.Data.SqlClient;

namespace Personal_ExpenseTracker.Models
{
    public class DisplayAllDB
    {
        SqlConnection con = new SqlConnection(@"server=DESKTOP-TOS0I44\SQLEXPRESS;database=ExpenseTracker;Integrated Security=true");

        public DisplayCls getAllData(int userid)
        {
            try
            {
                DisplayCls getall = new DisplayCls();

                SqlCommand cmd = new SqlCommand("sp_GetAllData", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@userid", userid);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while(dr.Read())
                {
                    getall.TotalIncome = Convert.ToDecimal(dr["TotalIncome"]);
                    getall.TotalExpense = Convert.ToDecimal(dr["TotalExpense"]);
                }
                con.Close();
                return getall;
            }

            catch(Exception)
            {
                if(con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                throw;
            }
        }
    }
}
