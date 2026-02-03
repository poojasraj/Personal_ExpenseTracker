using System.ComponentModel.DataAnnotations;

namespace Personal_ExpenseTracker.Models
{
    public class LoginCls
    {
        public int User_Id { set; get; }
        [Required]
        public string? Username { set; get; }
        [Required]
        public string? Password { set; get; }
    }
}
