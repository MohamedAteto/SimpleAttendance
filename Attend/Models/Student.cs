using System.ComponentModel.DataAnnotations;

namespace Attend.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        public string? Name { get; set; }
        [EmailAddress]
        public string? Email { get; set; } 

        public List<Attendance> attendances { get; set; } = new List<Attendance>();

    }
}
