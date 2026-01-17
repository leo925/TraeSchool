namespace TraeSchool.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string StudentId { get; set; }
        public int ClassId { get; set; }
        public int GuardianId { get; set; }
        
        // Navigation properties
        public Class Class { get; set; }
        public Guardian Guardian { get; set; }
    }
}