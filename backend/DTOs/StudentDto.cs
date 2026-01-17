namespace TraeSchool.DTOs
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string StudentId { get; set; }
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public int GuardianId { get; set; }
        public string GuardianName { get; set; }
    }
}