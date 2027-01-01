using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project_School.Models
{
    public class Teacher //Dependent Entity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TeacherId { get; set; }
        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, ErrorMessage = "First name cannot be longer than 50 characters.")]
        [MaxLength(50)]
        [Column("first_name")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50, ErrorMessage = "Last name cannot be longer than 50 characters.")]
        [MaxLength(50)]
        [Column("last_name")]
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public DateOnly DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string? Address { get; set; }
        [Phone(ErrorMessage = "Invalid phone number format.")]
        [RegularExpression(@"^(?:\+855|0)\d{8,9}$",
        ErrorMessage = "Invalid Cambodian phone number")]
        [StringLength(15, MinimumLength = 9)]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string? TeacherUrl { get; set; }
        [NotMapped]
        public IFormFile? TeacherImage { get; set; }
        public int DepartmentId { get; set; } //Foriegn Key
        public Department? Departments { get; set; } //Navigation Property
        public int TeacherTypeId { get; set; } //Foriegn Key
        public TeacherType? TeacherTypes { get; set; }
    }
}