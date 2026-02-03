using System.Data;
using System.Data.SqlClient;

namespace Personal_ExpenseTracker.Models
{
    public class DBCls
    {
        SqlConnection con = new SqlConnection(@"server=DESKTOP-TOS0I44\SQLEXPRESS;database=ExpenseTracker;Integrated Security=true");

        public string InsertUserDB(UserCls usercls)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_UserInsert", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@fname", usercls.FullName);//get
                cmd.Parameters.AddWithValue("@email", usercls.Email);
                cmd.Parameters.AddWithValue("@uname", usercls.Username);
                cmd.Parameters.AddWithValue("@upass", usercls.Password);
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
        public int? UserLogin(LoginCls logincls)
        {
            try
            {
                int? userid = null;//will store userid if login succeeds
                SqlCommand cmd = new SqlCommand("sp_Login", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@username", logincls.Username);
                cmd.Parameters.AddWithValue("@upass", logincls.Password);//get
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if(dr.Read())
                {
                    userid = Convert.ToInt32(dr["User_Id"]);
                }
                con.Close();
                return userid;//null if login fails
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
