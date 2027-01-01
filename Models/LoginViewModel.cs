using System.ComponentModel.DataAnnotations;

namespace Project_School.Models
{
    public class LoginViewModel
    {
        [Required, StringLength(50)]
        [Display(Name = "Username")]
        public string UserName { get; set; } = "";

        [Required, StringLength(100, MinimumLength = 8)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";
    }
}
