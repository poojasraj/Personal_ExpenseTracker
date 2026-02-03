using Microsoft.AspNetCore.Mvc;
using Personal_ExpenseTracker.Models;

namespace Personal_ExpenseTracker.Controllers
{
    public class UserInsertController : Controller
    {
        DBCls dbobj = new DBCls();
        public IActionResult Insert_Pageload()
        {
            return View();
        }
        public IActionResult Insert_Click(UserCls usercls)
        {
            try
            {
                if(ModelState.IsValid)
                {
                    string resp = dbobj.InsertUserDB(usercls);
                    TempData["msg"] = resp;
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return View("Insert_Pageload");
        }
    }
}
