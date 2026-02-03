using Microsoft.AspNetCore.Mvc;
using Personal_ExpenseTracker.Models;

namespace Personal_ExpenseTracker.Controllers
{
    public class UserLoginController : Controller
    {
        DBCls dbobj = new DBCls();
        public IActionResult Login_Pageload()
        {
            return View();
        }
        public IActionResult Login_Click(LoginCls logincls)
        {
            try
            {
                if(ModelState.IsValid)
                {
                    int? userid = dbobj.UserLogin(logincls);
                    if(userid != null)
                    {
                        HttpContext.Session.SetInt32("UserId", userid.Value);
                        
                        TempData["Successmsg"] = "Login Success";
                        return RedirectToAction("DisplayAll_Pageload", "DisplayAll");
                    }
                    else
                    {
                        TempData["Errormsg"] = "Invalid Login";
                        return RedirectToAction("Login_Pageload");
                    }
                }
            }
            catch(Exception)
            {
                TempData["Errormsg"] = "Something went wrong.Please try again!";
                return RedirectToAction("Login_Pageload");
            }
            return View("Login_Pageload");
        }
    }
}
