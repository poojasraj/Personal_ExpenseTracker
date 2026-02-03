using Microsoft.AspNetCore.Mvc;
using Personal_ExpenseTracker.Models;

namespace Personal_ExpenseTracker.Controllers
{
    public class CategoryController : Controller
    {
        DBInsertCls dbobj = new DBInsertCls();
        public IActionResult Category_Pageload()
        {
            int? userid = HttpContext.Session.GetInt32("UserId");
            if(userid == null)
            {
                return RedirectToAction("Login_Pageload", "UserLogin");
            }
            return View();
        }
        [HttpPost]
        public IActionResult Category_Click(Category catcls)
        {
            try
            {
                if(ModelState.IsValid)
                {
                    int? userid = HttpContext.Session.GetInt32("UserId");
                    if (userid == null)
                    {
                        return RedirectToAction("Login_Pageload", "UserLogin");
                    }
                    catcls.User_Id = userid.Value;
                    dbobj.InsertCategory(catcls);

                    TempData["cat_msg"] = "Category Added Successfully";
                    return View("Category_Pageload");
                }
            }
            catch(Exception ex)
            {
                TempData["cat_msg"] = ex.Message;
            }
            return View("Category_Pageload");
        }
    }
}
