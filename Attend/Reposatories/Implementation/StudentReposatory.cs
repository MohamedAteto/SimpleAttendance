using Attend.Data;
using Attend.Models;
using Attend.Reposatories.Interfaces;

namespace Attend.Reposatories.Implementation
{
    public class StudentReposatory : IStudent
    {

        private readonly AppDbContext _context;

        public StudentReposatory(AppDbContext context)
        {
            _context = context;
        }


        public void AddStudent(Student student)
        {
            _context.students.Add(student);
        }

        public void DeleteStudent(int id)
        {
            var item = _context.students.Find(id);
            _context.students.Remove(item);
        }

        public List<Student> GetAllStudents()
        {
            return _context.students.ToList();
        }

        public Student GetStudentById(int id)
        {
            var item = _context.students.Find(id);
            return item;
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void UpdateStudent(Student student)
        {
            _context.students.Update(student);
        }
    }
}
