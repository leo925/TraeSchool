using TraeSchool.Models;
using Microsoft.EntityFrameworkCore;

namespace TraeSchool.Contexts
{
    public class SchoolContext : DbContext
    {
        public SchoolContext(DbContextOptions<SchoolContext> options) : base(options)
        {}
        
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Guardian> Guardians { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Student> Students { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships
            modelBuilder.Entity<Class>()
                .HasOne(c => c.Teacher)
                .WithMany(t => t.Classes)
                .HasForeignKey(c => c.TeacherId);
            
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Class)
                .WithMany(c => c.Students)
                .HasForeignKey(s => s.ClassId);
            
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Guardian)
                .WithMany(g => g.Students)
                .HasForeignKey(s => s.GuardianId);
                
            // Seed initial data if needed
            modelBuilder.Entity<Teacher>().HasData(
                new Teacher { Id = 1, FirstName = "John", LastName = "Smith", Email = "john.smith@school.com", Phone = "555-1234", Subject = "Mathematics", HireDate = new DateTime(2021, 1, 17, 0, 0, 0, DateTimeKind.Utc) },
                new Teacher { Id = 2, FirstName = "Jane", LastName = "Doe", Email = "jane.doe@school.com", Phone = "555-5678", Subject = "English", HireDate = new DateTime(2023, 1, 17, 0, 0, 0, DateTimeKind.Utc) }
            );
            
            modelBuilder.Entity<Guardian>().HasData(
                new Guardian { Id = 1, FirstName = "Michael", LastName = "Johnson", Email = "michael.johnson@example.com", Phone = "555-9012", Address = "123 Main St", Relationship = "Father" },
                new Guardian { Id = 2, FirstName = "Sarah", LastName = "Williams", Email = "sarah.williams@example.com", Phone = "555-3456", Address = "456 Oak Ave", Relationship = "Mother" }
            );
            
            modelBuilder.Entity<Class>().HasData(
                new Class { Id = 1, Name = "Grade 10 Math", Grade = "10", Section = "A", TeacherId = 1 },
                new Class { Id = 2, Name = "Grade 11 English", Grade = "11", Section = "B", TeacherId = 2 }
            );
            
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, FirstName = "Alex", LastName = "Johnson", DateOfBirth = new DateTime(2010, 1, 17, 0, 0, 0, DateTimeKind.Utc), Gender = "Male", StudentId = "STU001", ClassId = 1, GuardianId = 1 },
                new Student { Id = 2, FirstName = "Emma", LastName = "Williams", DateOfBirth = new DateTime(2009, 1, 17, 0, 0, 0, DateTimeKind.Utc), Gender = "Female", StudentId = "STU002", ClassId = 2, GuardianId = 2 }
            );
        }
    }
}