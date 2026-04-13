using Attend.Models;

namespace Attend.Reposatories.Interfaces
{
    public interface IStudent
    {
        public List<Student> GetAllStudents();
        public Student GetStudentById(int id);
        public void AddStudent(Student student);
        public void UpdateStudent(Student student);
        public void DeleteStudent(int id);


        public void Save();
    }
}
