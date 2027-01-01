using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace Project_School.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string StudentCode { get; set; }
        public string FirstNameKh { get; set; }
        public string LastNameKh { get; set; }
        public string FullNameKh => $"{FirstNameKh} {LastNameKh}";
        public string FirstNameEn { get; set; }
        public string LastNameEn { get; set; }
        public string FullNameEn => $"{FirstNameEn} {LastNameEn}";
        public string Gender { get; set; }
        [Required(ErrorMessage = "Please select a date of birth")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime DateOfBirth { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? StudentUrl { get; set; }
        [NotMapped]
        public IFormFile? StudentImage { get; set; }
        // Foreign Key
        public int ParentId { get; set; }
        // Navigation Property
        public Parent? Parent { get; set; }
    }
}
