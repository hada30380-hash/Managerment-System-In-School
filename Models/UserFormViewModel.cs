using System.ComponentModel.DataAnnotations;

namespace Project_School.Models
{
    public class UserFormViewModel
    {
        public int AppUserId { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "Username")]
        public string UserName { get; set; } = "";

        // Required when adding; leave blank when editing to keep the old one
        [StringLength(100, MinimumLength = 8)]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Required, RegularExpression("Admin|User")]
        public string Role { get; set; } = "User";

        public IFormFile? ImageFile { get; set; }
        public string? Image { get; set; }
    }
}
