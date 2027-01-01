namespace Project_School.Models
{
    public class Parent
    {
        public int ParentId { get; set; }
        public string FatherName { get; set; } = "";
        public string? MotherName { get; set; }
        public string? GuardianName { get; set; }
        public string? Phone { get; set; }
        public string? Occupation { get; set; }
        public string? NationalID { get; set; }
        public string? Address { get; set; }
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}