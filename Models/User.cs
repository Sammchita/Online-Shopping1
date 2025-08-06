using System.ComponentModel.DataAnnotations;

namespace OnlineShopping1.Models
{
    public class User
    {
        public int Id { get; set; }
        [DataType(DataType.EmailAddress,ErrorMessage="email is invalid")]
        public string UserName { get; set; }
        [DataType(DataType.Password)]
        [StringLength(50,MinimumLength =6,ErrorMessage ="Password length should be atleast 6 character")]
        public string Password { get; set; }
        public string UserType { get; set; }
    }
}
