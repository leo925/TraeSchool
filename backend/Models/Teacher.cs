namespace TraeSchool.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Subject { get; set; }
        public DateTime HireDate { get; set; }
        
        // Navigation properties
        public ICollection<Class> Classes { get; set; }
    }
}