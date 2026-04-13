using System.ComponentModel.DataAnnotations.Schema;

namespace Attend.Models
{
    public class Attendance
    {
        public int AttendanceId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public int Status { get; set; }


        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student? Student { get; set; }




        public int SubjectId { get; set; }
        [ForeignKey("SubjectId")]
        public Subject? Subject { get; set; }


    }
}
