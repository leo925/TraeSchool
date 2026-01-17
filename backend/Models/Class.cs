namespace TraeSchool.Models
{
    public class Class
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Grade { get; set; }
        public string Section { get; set; }
        public int TeacherId { get; set; }
        
        // Navigation properties
        public Teacher Teacher { get; set; }
        public ICollection<Student> Students { get; set; }
    }
}