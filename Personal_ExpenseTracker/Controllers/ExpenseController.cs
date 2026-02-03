using Microsoft.AspNetCore.Mvc;
using Personal_ExpenseTracker.Models;

namespace Personal_ExpenseTracker.Controllers
{
    public class ExpenseController : Controller
    {
        DBExpenseCls dbobj = new DBExpenseCls();
        public IActionResult Expense_Pageload()
        {
            int? userid = HttpContext.Session.GetInt32("UserId");
            if (userid == null)
            {
                return RedirectToAction("Login_Pageload", "UserLogin");
            }
            ExpenseViewModel model = new ExpenseViewModel();
            {
                model.Expense = new ExpenseCls();
                model.CategoryList = dbobj.GetCategoriesbyUser(userid.Value);
            }
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Expense_Click(ExpenseViewModel model)
        {
            int? userid = HttpContext.Session.GetInt32("UserId");
            if (userid == null)
            {
                return RedirectToAction("Login_Pageload", "UserLogin");
            }

            if (!ModelState.IsValid)
            {
                model.CategoryList = dbobj.GetCategoriesbyUser(userid.Value);
                return View("Expense_Pageload", model);
            }
            try
            {
               
                    model.Expense.User_Id = userid.Value;
                    string res = dbobj.InsertExpense(model.Expense);

                    TempData["exp_msg"] = res;

                    //clear form
                    model.Expense = new ExpenseCls();
                    
                
                //If validation fails reloads dropdown
                model.CategoryList = dbobj.GetCategoriesbyUser(userid.Value);
                return View("Expense_Pageload",model);

            }

            catch (Exception ex)
            {
                model.CategoryList = dbobj.GetCategoriesbyUser(userid.Value);
                TempData["exp_msg"] = ex.Message;
                return View("Expense_Pageload", model);
            }
            
        }
        public IActionResult Delete_Expense(int id)
        {

            int? userid = HttpContext.Session.GetInt32("UserId");
            if (userid == null)
            {
                return RedirectToAction("Login_Pageload", "UserLogin");
            }
            try
            {
                dbobj.DeleteExpense(id);
                TempData["exp_msg"] = "Expense Deleted Successfully";
            }
            catch(Exception ex) 
            {
                TempData["exp_msg"] = ex.Message;
            }
            return RedirectToAction("ExpenseList_Pageload","ExpenseList");
        }

        //GET:Load Edit Page
        public IActionResult Edit_Expense(int id)
        {
            int? userid = HttpContext.Session.GetInt32("UserId");
            if (userid == null)
            {
                return RedirectToAction("Login_Pageload", "UserLogin");
            }
            ExpenseCls expense = dbobj.GetExpense(id);

            if (expense == null)
            {
                return View("ExpenseList_Pageload");
            }
            ExpenseViewModel model = new ExpenseViewModel();
            {
                model.Expense = expense;//use fetched data
                model.CategoryList = dbobj.GetCategoriesbyUser(userid.Value);
            }
            return View(model);
        }

        //POST:Update Expense
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateExpense(ExpenseViewModel model)
        {
            int? userid = HttpContext.Session.GetInt32("UserId");
            if (userid == null)
            {
                return RedirectToAction("Login_Pageload", "UserLogin");
            }
            if(!ModelState.IsValid)
            {
                model.CategoryList = dbobj.GetCategoriesbyUser(userid.Value);
                return View(model);
            }
            try
            {
                dbobj.UpdateExpense(model.Expense);
                TempData["exp_msg"] = "Expense Updated Successfully";
            }
            catch (Exception ex)
            {
                TempData["exp_msg"] = ex.Message;
                model.CategoryList = dbobj.GetCategoriesbyUser(userid.Value);
                return View(model);
            }
            return RedirectToAction("ExpenseList_Pageload","ExpenseList");
        }
    }
}
