using System.ComponentModel.DataAnnotations;

namespace Personal_ExpenseTracker.Models
{
    public class UserCls
    {
        public int User_Id { set; get; }
        [Required]
        public string? FullName { set; get; }
        public string? Email { set; get; }
        public string? Username { set; get; }
        public string? Password { set; get; }
        [DataType(DataType.DateTime)]
        public DateTime CreatedDate { set; get; }

    }
}
