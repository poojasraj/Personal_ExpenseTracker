using Microsoft.AspNetCore.Mvc;
using Personal_ExpenseTracker.Models;

namespace Personal_ExpenseTracker.Controllers
{
    public class ExpenseListController : Controller
    {
        DBExpenseCls dbobj = new DBExpenseCls();
        public IActionResult ExpenseList_Pageload()
        {
            int? userid = HttpContext.Session.GetInt32("UserId");
            if (userid == null)
            {
                return RedirectToAction("Login_Pageload", "UserLogin");
            }

            List<ExpenseListCls> expenses = dbobj.GetExpensesbyUser(userid.Value);

            return View(expenses);
        }
    }
}
