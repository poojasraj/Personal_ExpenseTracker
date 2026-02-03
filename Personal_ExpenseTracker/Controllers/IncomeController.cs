using Microsoft.AspNetCore.Mvc;
using Personal_ExpenseTracker.Models;

namespace Personal_ExpenseTracker.Controllers
{
    public class IncomeController : Controller
    {
        DBInsertCls dbobj = new DBInsertCls();
        public IActionResult Income_Pageload()
        {
            int? userid = HttpContext.Session.GetInt32("UserId");
            if(userid == null)
            {
                return RedirectToAction("Login_Pageload", "UserLogin");
            }
            return View();
        }
        public IActionResult Income_Click(IncomeCls income)
        {
            try
            {
                if(ModelState.IsValid)
                {
                    int? userid = HttpContext.Session.GetInt32("UserId");
                    if(userid == null)
                    {
                        return RedirectToAction("Login_Pageload", "UserLogin");
                    }

                    income.User_Id = userid.Value;
                    dbobj.InsertIncome(income);

                    TempData["inc_msg"] = "Income Added Successfully";
                    return View("Income_Pageload");
                }
            }
            catch (Exception ex)
            {
                TempData["inc_msg"] = ex.Message;
            }
            return View("Income_Pageload");
        }
    }
}
