using Attend.Data;
using Attend.Models;
using Attend.Reposatories.Interfaces;

namespace Attend.Reposatories.Implementation
{
    public class SubjectReposatory : ISubject
    {
        private readonly AppDbContext _context;
        public SubjectReposatory(AppDbContext context)
        {
            _context = context;
        }


        public void AddSubject(Subject subject)
        {
            _context.subjects.Add(subject);
        }

        public void DeleteSubject(int id)
        {
            var item = _context.subjects.Find(id);
            _context.subjects.Remove(item);
        }

        public List<Subject> GetAllSubjects()
        {
            return _context.subjects.ToList();
        }

        public Subject GetSubjectById(int id)
        {
            var item = _context.subjects.Find(id);
            return item;
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void UpdateSubject(Subject subject)
        {
            _context.subjects.Update(subject);
        }
    }
}
