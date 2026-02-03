using Microsoft.AspNetCore.Mvc;
using Personal_ExpenseTracker.Models;

namespace Personal_ExpenseTracker.Controllers
{
    public class DisplayAllController : Controller
    {
        DisplayAllDB dbobj = new DisplayAllDB();
        public IActionResult DisplayAll_Pageload()
        {
            int? userid = HttpContext.Session.GetInt32("UserId");
            if(userid == null)
            {
                return View("Login_Pageload");
            }
            var data = dbobj.getAllData(userid.Value);
            return View(data);
               
        }
    }
}
