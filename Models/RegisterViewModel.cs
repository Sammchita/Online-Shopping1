using System.ComponentModel.DataAnnotations;

namespace OnlineShopping1.Models
{
    public class RegisterViewModel
    {

        [DataType(DataType.EmailAddress, ErrorMessage = "email is invalid")]
        public string UserName { get; set; }
        [DataType(DataType.Password)]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Password length should be atleast 6 character")]
        public string Password { get; set; }

        [Compare("Password",ErrorMessage="Password doesn't match")]

        [DataType(DataType.Password)]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Password length should be atleast 6 character")]
        public string ConfirmPassword { get; set; }
    }
}
