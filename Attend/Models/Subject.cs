using System.ComponentModel.DataAnnotations;

namespace Attend.Models
{
    public class Subject
    {
        [Key]
        public int SubjectId { get; set; }
        public string? SubjectName { get; set; }


        public List<Attendance> attendances { get; set; } = new List<Attendance>();
    }
}
